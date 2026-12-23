using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common.GameConfigs;
// using UE.Toolkit.Reloaded.Common.GameConfigs;
using FTransform = UE.Toolkit.Core.Types.Unreal.UE5_4_4.FTransform;

namespace UE.Toolkit.Reloaded.Unreal;

public class UnrealSpawning : IUnrealSpawning
{
    private IUnrealClasses Classes;
    private IUnrealFactory Factory;
    private IUnrealState State;
    private IUnrealObjects Objects;
    private IUnrealStrings Strings;

    private delegate nint StaticConstructObject_Internal(nint pParams);

    private unsafe nint StaticConstructObject_InternalImpl(nint pParams)
    {
        var result = _StaticConstructObjectInternal.Hook.OriginalFunction(pParams);
        if (result != nint.Zero)
            UnrealObjects._onObjectConstructed?.Invoke(new((UObjectBase*)result));
        return result;
    }

    private SHFunction<StaticConstructObject_Internal> _StaticConstructObjectInternal;

    private delegate nint UWorld_SpawnActor(nint pSelf, nint pActorClass, nint pTransform, nint spawnParams);

    private SHFunction<UWorld_SpawnActor> _SpawnActor;

    private delegate nint StaticLoadObject(nint pClass, nint pOuter, nint pName, nint pFilename, int loadFlags,
        nint pSandbox, byte bAllowObjectReconciliation, nint pInstancingContext);

    private SHFunction<StaticLoadObject> _StaticLoadObject;
    
    public IUObject? SpawnObject<TObject>(string Name, IUObject? Owner) where TObject : unmanaged
        => Classes.GetClassInfoFromClass<TObject>(out var Class) ? SpawnObject(Name, Class, Owner) : null;

    public IUObject? SpawnObject(string Name, IUClass Class, IUObject? Owner)
    {
        var Params = Factory.CreateFStaticConstructObjectParameters();
        Params.SetParams(Class, Owner, new FName(Name));
        var pObj = _StaticConstructObjectInternal.Wrapper(Params.Ptr);
        var newObj = pObj != nint.Zero ? Factory.CreateUObject(pObj) : null;
        if (newObj != null && Owner == null)
            Objects.GUObjectArray.AddToRootSet(newObj.InternalIndex);
        return newObj;
    }
    
    public IUObject? SpawnActor<TObject>(string Name) where TObject : unmanaged
        => Classes.GetClassInfoFromClass<TObject>(out var Class) ? SpawnActor(Name, Class) : null;

    public IUObject? SpawnActor(string Name, IUClass Class)
        => State.GetCurrentPlayWorld(out var World) ? SpawnActor(Name, Class, World) : null;
    
    public IUObject? SpawnActor<TObject>(string Name, FTransform Transform) where TObject : unmanaged
        => Classes.GetClassInfoFromClass<TObject>(out var Class) ? SpawnActor(Name, Class, Transform) : null;

    public IUObject? SpawnActor(string Name, IUClass Class, FTransform Transform)
        => State.GetCurrentPlayWorld(out var World) ? SpawnActor(Name, Class, World, Transform) : null;

    public IUObject? SpawnActor<TObject>(string Name, IUObject World) where TObject : unmanaged
        => Classes.GetClassInfoFromClass<TObject>(out var Class) ? SpawnActor(Name, Class, World) : null;

    public IUObject? SpawnActor(string Name, IUClass Class, IUObject World)
        => SpawnActor(Name, Class, World, new());
    
    public IUObject? SpawnActor<TObject>(string Name, IUObject World, FTransform Transform) where TObject : unmanaged
        => Classes.GetClassInfoFromClass<TObject>(out var Class) ? SpawnActor(Name, Class, World, Transform) : null;

    public IUObject? SpawnActor(string Name, IUClass Class, IUObject World, FTransform Transform)
    {
        var spawnParams = Factory.CreateFActorSpawnParameters();
        spawnParams.SetParams(new(Name), EObjectFlags.RF_Transactional);
        var pTransform = GameConfig.Instance.CreateTransform(Transform);
        var result = _SpawnActor.Wrapper(World.Ptr, Class.Ptr, pTransform.Ptr, spawnParams.Ptr);
        Factory.Memory!.Free(pTransform.Ptr);
        return result != nint.Zero ? Factory.CreateUObject(result) : null;   
    }

    public IUObject? LoadObject(string Path)
    {
        return Classes.GetClassInfoFromName("UObject", out var Class) ? LoadObject(Class, Path, null) : null;
    }
    
    public IUObject? LoadObject(string Path, IUObject? Outer)
        => Classes.GetClassInfoFromName("UObject", out var Class) ? LoadObject(Class, Path, Outer) : null;
    
    public IUObject? LoadObject<TObject>(string Path, IUObject? Outer) where TObject : unmanaged
        => Classes.GetClassInfoFromClass<TObject>(out var Class) ? LoadObject(Class, Path, Outer) : null;

    public IUObject? LoadObject(IUClass Class, string Path, IUObject? Outer)
    {
        var pPath = Strings.CreateStringForStaticLoadObject(Path);
        var pFilePath = Strings.CreateStringForStaticLoadObject();
        var result = _StaticLoadObject.Wrapper(Class.Ptr, Outer?.Ptr ?? nint.Zero, pPath, pFilePath, 0, 
            nint.Zero, 1, nint.Zero);
        Strings.FreeStringForStaticLoadObject(pPath);
        var uobj = result != nint.Zero ? Factory.CreateUObject(result) : null;
        if (uobj != null && Outer == null)
            Objects.GUObjectArray.AddToRootSet(uobj.InternalIndex);
        return uobj;
    }

    public UnrealSpawning(IUnrealClasses classes, IUnrealFactory factory, IUnrealState state,
        IUnrealObjects objects, IUnrealStrings strings)
    {
        Classes = classes;
        Factory = factory;
        State = state;
        Objects = objects;
        Strings = strings;

        _SpawnActor = new();
        _StaticConstructObjectInternal = new(StaticConstructObject_InternalImpl);
        _StaticLoadObject = new();
    }
}