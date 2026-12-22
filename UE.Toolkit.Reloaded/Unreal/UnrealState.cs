using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X64;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using WorldType = UE.Toolkit.Core.Types.Unreal.UE5_4_4.WorldType;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common;

namespace UE.Toolkit.Reloaded.Unreal;

public class UnrealState : IUnrealState
{
    private IUnrealFactory Factory;
    private IUnrealClasses Classes;
    private IUnrealObjects Objects;
    private IReloadedHooks Hooks;

    private nint GEngine;
   
    // Based on UE's implementation of UEngine::GetCurrentPlayWorld
    public unsafe bool GetCurrentPlayWorld(out IUObject? TargetWorld)
    {
        TargetWorld = null;
        if (GEngine == nint.Zero) return false;
        var UEngine = Factory.CreateUEngine(*(nint*)GEngine);
        IUObject? NoneWorld = null;
        foreach (var WorldContext in UEngine.GetWorldList())
        {
            if (WorldContext.GetWorld() == nint.Zero) continue;
            switch (WorldContext.GetWorldType())
            {
                case WorldType.Game:
                    TargetWorld = Factory.CreateUObject(WorldContext.GetWorld());
                    break;
                case WorldType.None:
                    NoneWorld = Factory.CreateUObject(WorldContext.GetWorld());
                    break;
            }
            if (TargetWorld != null) break;
        }
        // For Persona 3 Reload, there is only one active world containing a list of streamed sublevels (LV_Xrd777)
        // which is of type WorldType.None
        TargetWorld ??= NoneWorld;
        return TargetWorld != null;
    }

    public bool GetSubsystem<TSubsystem>(IUGameInstance? GameInstance, out IUObject? Subsystem)
        where TSubsystem : unmanaged
    {
        if (!Classes.GetClassInfoFromClass<TSubsystem>(out var Class))
        {
            Subsystem = null;
            return false;
        }
        return GetSubsystem(GameInstance, Class, out Subsystem);
    }

    public bool GetSubsystem(IUGameInstance? GameInstance, IUClass? SubsystemType, out IUObject? SubsystemObj)
        => GameInstance.TryGetSubsystem(SubsystemType, out SubsystemObj);

    public bool GetGEngine(out IUEngine? Engine)
    {
        Engine = GEngine != nint.Zero ? Factory.CreateUEngine(GEngine) : null;
        return Engine != null;
    }

    private int GameEngineTickOffset;
    private int GameEngineLoadMapOffset;
    
    [Function(CallingConventions.Microsoft)]
    private delegate byte UGameEngine_Tick(nint self, float DeltaSeconds, byte bIdleMode);

    private IHook<UGameEngine_Tick>? _UGameEngine_Tick;

    private byte UGameEngine_TickImpl(nint self, float DeltaSeconds, byte bIdleMode)
    {
        var selfObj = Factory.CreateUObject(self);
        OnGameEngineTick(selfObj, DeltaSeconds, bIdleMode);
        return _UGameEngine_Tick!.OriginalFunction(self, DeltaSeconds, bIdleMode);
    }

    public Action<IUObject, float, byte> OnGameEngineTick { get; set; } = (_, _, _) => { };
    
    [Function(CallingConventions.Microsoft)]
    private delegate byte UGameEngine_LoadMap(nint self, nint worldContext, nint url, nint pending, nint error);

    private byte UGameEngine_LoadMapImpl(nint self, nint worldContext, nint url, nint pending, nint error)
    {
        var selfObj = Factory.CreateUObject(self);
        var context = Factory.CreateFWorldContext(worldContext);
        var urlObj = Factory.CreateFURL(url);
        OnPreLoadMap(selfObj, context, urlObj);
        var result = _UGameEngine_LoadMap!.OriginalFunction(self, worldContext, url, pending, error);
        OnPostLoadMap(selfObj, context);
        return result;
    }

    private IHook<UGameEngine_LoadMap>? _UGameEngine_LoadMap;
    
    public Action<IUObject, IFWorldContext, IFURL> OnPreLoadMap { get; set; } = (_, _, _) => { };
    public Action<IUObject, IFWorldContext> OnPostLoadMap { get; set; } = (_, _) => { };

    private unsafe void TryHookUGameEngineFunctions(ToolkitUObject<UObjectBase> obj)
    {
        if (!Classes.GetClassInfoFromName("UGameEngine", out var gameEngine))
        {
            Log.Error("Could not retrieve class information for UGameEngine!");
            Objects.OnObjectLoaded -= TryHookUGameEngineFunctions;
            return;
        }

        if (gameEngine!.ClassDefaultObject == null) return;
        var pTick = *(nint*)(gameEngine.ClassDefaultObject.VTable + GameEngineTickOffset);
        Log.Information($"Found UGameEngine::Tick at 0x{pTick:x}");
        _UGameEngine_Tick ??= Hooks.CreateHook<UGameEngine_Tick>(UGameEngine_TickImpl, pTick).Activate();
        
        var pLoadMap = *(nint*)(gameEngine.ClassDefaultObject.VTable + GameEngineLoadMapOffset);
        Log.Information($"Found UGameEngine::LoadMap at 0x{pLoadMap:x}");
        _UGameEngine_LoadMap ??= Hooks.CreateHook<UGameEngine_LoadMap>(UGameEngine_LoadMapImpl, pLoadMap).Activate();
        
        Objects.OnObjectLoaded -= TryHookUGameEngineFunctions;
    }

    public UnrealState(IUnrealFactory _Factory, IUnrealClasses _Classes, IUnrealObjects _Objects, IReloadedHooks _Hooks)
    {
        Factory = _Factory;
        Classes = _Classes;
        Objects = _Objects;
        Hooks = _Hooks;
        
        Project.Scans.AddScan("GEngine", x => GEngine = x);
        
        Project.Settings.UsingSetting<int>(Constants.UnrealIniId, "Tick", "UGameEngine", 
            value => GameEngineTickOffset = value);
        Project.Settings.UsingSetting<int>(Constants.UnrealIniId, "LoadMap", "UGameEngine", 
            value => GameEngineLoadMapOffset = value);
        Objects.OnObjectLoaded += TryHookUGameEngineFunctions;
    }
}