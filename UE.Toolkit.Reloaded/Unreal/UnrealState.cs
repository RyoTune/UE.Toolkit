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

    private unsafe void TryHookUGameEngineTick(ToolkitUObject<UObjectBase> obj)
    {
        if (!Classes.GetClassInfoFromName("UGameEngine", out var gameEngine))
        {
            Log.Error("Could not retrieve class information for UGameEngine!");
            Objects.OnObjectLoaded -= TryHookUGameEngineTick;
            return;
        }

        if (gameEngine!.ClassDefaultObject == null) return;
        var funcPtr = *(nint*)(gameEngine!.ClassDefaultObject.VTable + GameEngineTickOffset);
        Log.Information($"Found UGameEngine::Tick at 0x{funcPtr:x}");
        _UGameEngine_Tick ??= Hooks.CreateHook<UGameEngine_Tick>(UGameEngine_TickImpl, funcPtr).Activate();
        Objects.OnObjectLoaded -= TryHookUGameEngineTick;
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
        Objects.OnObjectLoaded += TryHookUGameEngineTick;
    }
}