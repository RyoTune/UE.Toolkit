#if DEBUG
using System.Diagnostics;
#endif
using Reloaded.Hooks.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using Reloaded.Mod.Interfaces.Internal;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Interfaces.ObjectWriters;
using UE.Toolkit.Reloaded.Common;
using UE.Toolkit.Reloaded.Common.GameConfigs;
using UE.Toolkit.Reloaded.Template;
using UE.Toolkit.Reloaded.DataTables;
using UE.Toolkit.Reloaded.ObjectWriters;
using UE.Toolkit.Reloaded.Toolkit;
using UE.Toolkit.Reloaded.Unreal;
using UnrealEssentials.Interfaces;
using IUnrealMemory = UE.Toolkit.Interfaces.IUnrealMemory;

namespace UE.Toolkit.Reloaded;

public class Mod : ModBase, IExports
{
#pragma warning disable CA2211
    public static Config Config = null!;
#pragma warning restore CA2211
    
    // Reloaded-II API
    private readonly IModLoader _modLoader;
    private readonly IReloadedHooks _hooks;
    private readonly ILogger _log;
    private readonly IMod _owner;

    private readonly IModConfig _modConfig;
    
    // Unreal Essentials API
    private readonly IUnrealEssentials _essentials;

    // Unreal Toolkit API
    private readonly IUnrealFactory _factory;
    private readonly UnrealNames _names;
    private readonly IUnrealMemory _memory;
    private readonly UnrealObjects _objects;
    private readonly DataTablesService _tables;
    private readonly TypeRegistry _typeRegistry;
    private readonly ObjectWriterService _writer;
    private readonly ToolkitApi _toolkit;
    private readonly UnrealStrings _strings;
    private readonly UnrealClasses _classes;
    private readonly Common.ResolveAddress _address;
    private readonly UnrealMethods _methods;
    private readonly UnrealState _state;
    private readonly UnrealSpawning _spawning;
    

    public Mod(ModContext context)
    {
        _modLoader = context.ModLoader;
        _hooks = context.Hooks!;
        _log = context.Logger;
        _owner = context.Owner;
        Config = context.Configuration;
        _modConfig = context.ModConfig;
#if DEBUG
        Debugger.Launch();
#endif
        Project.Initialize(_modConfig, _modLoader, _log, true);
        Log.LogLevel = Config.LogLevel;
        
        if (!_modLoader.GetController<IUnrealEssentials>().TryGetTarget(out _essentials))
        {
            throw new Exception(
                "Unreal Essentials is missing! Download the latest version from https://github.com/AnimatedSwine37/UnrealEssentials/releases");
        }
        
        // Setup game patterns and Unreal factory.
        GameConfig.SetGame(_modLoader.GetAppConfig().AppId, _essentials);

        _factory = GameConfig.Instance.Factory;
        _memory = GameConfig.Instance.Memory;
        _factory.Memory = _memory;
        Project.Settings.UsingSetting<int>(Constants.UnrealIniId, "WorldList", "UWorld", 
            value => _factory.WorldListOffset = value);
        _names = new();
        _objects = new(_factory);
        _tables = new();
        _typeRegistry = new();
        _strings = new();
        _address = new();
        _classes = new(_factory, _memory, _objects, _hooks, _address);
        _objects._addToClassList = _classes.AddToClassList;
        _methods = new(_factory, _memory, _classes, _objects, _hooks);
        _factory.ProcessEvent = _methods.CallProcessEvent;
        _factory.CreateReturnParam = _methods.CreateReturnParam;
        _state = new(_factory, _classes, _objects, _hooks);
        _spawning = new(_classes, _factory, _state, _objects, _strings);
        _classes.SetSpawningSingleton(_spawning);
        _writer = new(_objects, _tables, _memory, _classes, _factory);
        _toolkit = new(_writer, _essentials);
        
        _modLoader.AddOrReplaceController(_owner, _memory);
        _modLoader.AddOrReplaceController<IDataTables>(_owner, _tables);
        _modLoader.AddOrReplaceController<IUnrealObjects>(_owner, _objects);
        _modLoader.AddOrReplaceController<ITypeRegistry>(_owner, _typeRegistry);
        _modLoader.AddOrReplaceController<IToolkit>(_owner, _toolkit);
        _modLoader.AddOrReplaceController<IUnrealNames>(_owner, _names);
        _modLoader.AddOrReplaceController<IUnrealStrings>(_owner, _strings);
        _modLoader.AddOrReplaceController<IUnrealClasses>(_owner, _classes);
        _modLoader.AddOrReplaceController(_owner, _factory);
        _modLoader.AddOrReplaceController<IUnrealMethods>(_owner, _methods);
        _modLoader.AddOrReplaceController<IUnrealState>(_owner, _state);
        _modLoader.AddOrReplaceController<IUnrealSpawning>(_owner, _spawning);
        
        _modLoader.ModLoaded += OnModLoaded;
    }

    private void OnModLoaded(IModV1 mod, IModConfigV1 modConfig)
    {
        if (!Project.IsModDependent(modConfig)) return;
        
        var modDir = _modLoader.GetDirectoryForModId(modConfig.ModId);
        var toolkitDir = Path.Join(modDir, "ue-toolkit");
        if (Directory.Exists(toolkitDir)) _toolkit.AddToolkitFolder(toolkitDir);
    }

    #region Standard Overrides

    public override void ConfigurationUpdated(Config configuration)
    {
        // Apply settings from configuration.
        // ... your code here.
        Config = configuration;
        _log.WriteLine($"[{_modConfig.ModId}] Config Updated: Applying");
        Log.LogLevel = Config.LogLevel;
    }

    #endregion

    #region For Exports, Serialization etc.

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public Mod()
    {
    }
#pragma warning restore CS8618

    #endregion

    public Type[] GetTypes() =>
    [
        typeof(IDataTables), typeof(IUnrealObjects), typeof(IToolkit), typeof(ITypeRegistry), typeof(UObjectBase),
        typeof(IUnrealFactory), typeof(IUnrealNames), typeof(IUnrealMemory), typeof(IUnrealStrings),
        typeof(IUnrealClasses), typeof(IUnrealMethods), typeof(IUnrealState), typeof(IUnrealSpawning)
    ];
}