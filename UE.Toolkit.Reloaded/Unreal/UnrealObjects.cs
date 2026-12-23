using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UE.Toolkit.Core.Common;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common.GameConfigs;

// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Reloaded.Unreal;

public unsafe class UnrealObjects : IUnrealObjects
{
    private delegate FText* FText_FromString(FText* ptr, FString* str);

    private readonly SHFunction<FText_FromString>? _FText_FromString = new();

    private delegate FString* FText_ToString(FText* text);

    private readonly SHFunction<FText_ToString> _FText_ToString = new();

    private delegate void UObject_PostLoadSubobjects(nint self, nint outerInstanceGraph);

    private readonly SHFunction<UObject_PostLoadSubobjects> _UObject_PostLoadSubobjects;
    
    private delegate void UObject_BeginDestroy(nint self);

    private readonly SHFunction<UObject_BeginDestroy> _UObject_BeginDestroy;
    
    private static Action<nint>? _onObjectLoaded;
    private static Action<nint>? _onObjectDestroy;
    internal static Action<nint>? _onObjectConstructed;
    
    internal Action<IUClass> _addToClassList;

    internal ConcurrentDictionary<nint, Action<IUClass>> OnCDOLoaded = new();

    private void UObject_PostLoadSubobjectsImpl(nint self, nint outerInstanceGraph)
    {
        var Self = Factory.CreateUObject(self);
        if (Mod.Config.LogObjectsEnabled)
            Log.Information(
                $"{nameof(UObject_PostLoadSubobjectsImpl)} || {Self.NamePrivate} || {Self.ClassPrivate.NamePrivate}");

        _UObject_PostLoadSubobjects.Hook.OriginalFunction(self, outerInstanceGraph);
        _addToClassList(Self.ClassPrivate);
        _onObjectLoaded?.Invoke(self);
    }

    private void UObject_BeginDestroyImpl(nint self)
    {
        // if (Mod.Config.LogObjectsEnabled)
        //     Log.Information(
        //         $"{nameof(UObject_BeginDestroy)} || {ToolkitUtils.GetPrivateName(self)} || {ToolkitUtils.GetPrivateName((nint)((UObjectBase*)self)->ClassPrivate)}");

        _UObject_BeginDestroy.Hook.OriginalFunction(self);
        _onObjectDestroy?.Invoke(self);
    }

    private IUnrealFactory Factory;

    public UnrealObjects(IUnrealFactory factory)
    {
        Factory = factory;

        _UObject_PostLoadSubobjects = new(UObject_PostLoadSubobjectsImpl);
        _UObject_BeginDestroy = new(UObject_BeginDestroyImpl);

        Project.Scans.AddScan(nameof(GUObjectArray),
            result => GUObjectArray = factory.CreateUObjectArray(result));

        Project.Scans.AddScanHook(nameof(UStruct_IsChildOf),
            (result, hooks) => UStruct.UStruct_IsChildOf = hooks.CreateWrapper<UStruct_IsChildOf>(result, out _));

        _onObjectLoaded += objPtr => OnObjectLoaded?.Invoke(new((UObjectBase*)objPtr));
        _onObjectDestroy += objPtr => OnObjectBeginDestroy?.Invoke(new((UObjectBase*)objPtr));
        _onObjectConstructed += objPtr => OnObjectConstructed?.Invoke(new((UObjectBase*)objPtr));
    }

    public Action<ToolkitUObject<UObjectBase>>? OnObjectLoaded { get; set; }

    public Action<ToolkitUObject<UObjectBase>>? OnObjectBeginDestroy { get; set; }
    
    public Action<ToolkitUObject<UObjectBase>>? OnObjectConstructed { get; set; }

    public IUObjectArray GUObjectArray { get; private set; } = null!;

    // Remove ending _Repr from object types, to handle class based object dumps created in UE Toolkit 1.10+
    internal static string GetObjectTypeName<TObject>() where TObject : unmanaged
    {
        var Name = typeof(TObject).Name;
        return Name.EndsWith("_Repr") ? Name[1..^5] : Name[1..];
    }
    
    private void AddToCallback(Action<nint> func, ObjectLoadTarget target)
    {
        switch (target)
        {
            case ObjectLoadTarget.StaticConstructObject:
                _onObjectConstructed += func;
                break;
            case ObjectLoadTarget.PostLoadSubobjects:
            default:
                _onObjectLoaded += func;
                break;
        }
    }

    public void OnObjectLoadedByName<TObject>(string objName, Action<ToolkitUObject<TObject>> callback, ObjectLoadTarget target)
        where TObject : unmanaged
    {
        var ansiNameBytes = Marshal.StringToHGlobalAnsi(objName);
        AddToCallback(objPtr =>
        {
            if (((UObjectBase*)objPtr)->NamePrivate.ToSpanAnsi()
                .SequenceEqual(new((void*)ansiNameBytes, objName.Length)))
            {
                callback(new((TObject*)objPtr));
            }
        }, target);
    }

    public void OnObjectLoadedByName<TObject>(Action<ToolkitUObject<TObject>> callback, ObjectLoadTarget target)
        where TObject : unmanaged => OnObjectLoadedByName(GetObjectTypeName<TObject>(), callback, target);

    public void OnObjectLoadedByClass<TObject>(string objClass, Action<ToolkitUObject<TObject>> callback, ObjectLoadTarget target)
        where TObject : unmanaged
    {
        AddToCallback(objPtr =>
        {
            if (((UObjectBase*)objPtr)->IsChildOf(objClass)) callback(new((TObject*)objPtr));
        }, target);
    }

    public void OnObjectLoadedByClass<TObject>(Action<ToolkitUObject<TObject>> callback, ObjectLoadTarget target)
        where TObject : unmanaged => OnObjectLoadedByClass(GetObjectTypeName<TObject>(), callback, target);
    
    public void OnObjectLoadedByPath<TObject>(string objectPath, Action<ToolkitUObject<TObject>> callback, ObjectLoadTarget target)
        where TObject : unmanaged
    {
        AddToCallback(objPtr =>
        {
            if (string.Equals(ToolkitUtils.GetPathName(objPtr), objectPath, StringComparison.InvariantCultureIgnoreCase))
                callback(new((TObject*)objPtr));
        }, target);
    }
    
    private void ForEachObject(Func<IUObject, bool> Callback)
    {
        for (var i = 0; i < GUObjectArray.NumElements; i++)
        {
            var CurrentObject = GUObjectArray.IndexToObject(i);
            if (CurrentObject != null && Callback(CurrentObject))
                return;
        }
    }

    public IUObject? FindObjectByName(string objectName, string className)
    {
        IUObject? FoundObject = null;
        ForEachObject(x =>
        {
            if (x.NamePrivate.ToString() == objectName) FoundObject = x;
            return FoundObject != null;
        });
        return FoundObject;
    }

    public ToolkitUObject<TObject>? FindObjectByName<TObject>(string objectName) where TObject : unmanaged
    {
        var Object = FindObjectByName(objectName, GetObjectTypeName<TObject>());
        return Object != null ? new ToolkitUObject<TObject>((TObject*)Object.Ptr) : null;
    }

    public IUObject? FindObjectByClass(string className)
    {
        IUObject? FoundObject = null;
        ForEachObject(x =>
        {
            if (x.ClassPrivate.NamePrivate.ToString() == className) FoundObject = x;
            return FoundObject != null;
        });
        return FoundObject;
    }

    public ToolkitUObject<TObject>? FindObjectByClass<TObject>() where TObject : unmanaged
    {
        var Object = FindObjectByClass(GetObjectTypeName<TObject>());
        return Object != null ? new ToolkitUObject<TObject>((TObject*)Object.Ptr) : null;
    }

    public FText* CreateFText(string content)
    {
        var fstring = CreateFString(content);
        var ftext = (FText*)UnrealMemory._FMemory!.Malloc(GameConfig.Instance.GetFTextSize());
        _FText_FromString!.Wrapper(ftext, fstring);
        UnrealMemory._FMemory.Free((nint)fstring);
        
        return ftext;
    }
    
    public string FTextToString(FText* text) => _FText_ToString.Wrapper(text)->ToString();

    public FString* CreateFString(string content) => UnrealStringsStatic.CreateFString(content);

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value
}