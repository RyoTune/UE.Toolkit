using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common.GameConfigs;
using UE.Toolkit.Reloaded.Reflection.Common;
using UE.Toolkit.Reloaded.Unreal;
using UClass = UE.Toolkit.Core.Types.Unreal.UE5_4_4.UClass;

namespace UE.Toolkit.Reloaded.Reflection;

public abstract unsafe class BaseUObjectTypeFactory
{
    protected IUnrealFactory Factory { get; }
    protected IUnrealMemory Memory { get; }
    protected IUnrealClasses Classes { get; }
    protected IUnrealObjects Objects { get; }
    protected BaseTypeFactory TypeFactory { get; }
    internal IRegisterBlueprintMethods? RegisterBlueprintMethods { get; set; }
    internal IUnrealSpawning? Spawning { get; set; }
    
    #region Create FStruct type

    internal UnrealClasses.ConstructUScriptStruct _ConstructUScriptStruct;
    internal Action<IUScriptStruct> _AddScriptStruct;
    
    private readonly object _createStructLock = new();
    
    private bool CreateScriptStructInner(string Name, int Size, List<IFPropertyParams> Fields, out IUScriptStruct? Out)
    {
        Out = null;
        lock (_createStructLock)
        {
            if (!TypeFactory.CreateStructParam(Name, Size, Fields, out var Param))
                return false;
            var pScriptStruct = nint.Zero;
            _ConstructUScriptStruct((nint)(&pScriptStruct), Param!.Ptr);
            Out = Factory.CreateUScriptStruct(pScriptStruct);
        }
        // Immediately insert new ScriptStructs into the map so we can add additional properties to it without
        // waiting for UStruct::Link
        _AddScriptStruct(Out);
        return true;
    }

    public bool CreateScriptStruct(string Name, int Size, List<IFPropertyParams> Fields, out IUScriptStruct? Out)
        => CreateScriptStructInner(Name, Size, Fields, out Out);

    public bool CreateScriptStruct(string Name, int Size, Action<IUScriptStruct> PostConstruct, out IUScriptStruct? Out)
    {
        if (!CreateScriptStructInner(Name, Size, [], out Out)) return false;
        PostConstruct(Out!);
        return true;
    }
    
    private bool TryAddParameterToStruct(string ClassName, string Name, int Offset, Type Type)
    {
        if (TypeToFPropertyField.TryGetValue(Type, out var callback))
        {
            callback(ClassName, Name, Offset, out _);
            return true;
        }
        Log.Error($"{nameof(TryAddParameterToStruct)} || Could not determine the FProperty type for \"{Name}\" ({Type.FullName})");
        return false;
    }

    public bool CreateScriptStruct<TStruct>(string Name, out IUScriptStruct? Out) where TStruct : unmanaged
    {
        if (!CreateScriptStructInner(Name, sizeof(TStruct), [], out Out)) return false;
        var structType = typeof(TStruct);
        var fields = structType.GetFields();
        foreach (var field in fields)
        {
            if (!TryAddParameterToStruct("F" + Out!.NamePrivate, field.Name, 
                    (int)Marshal.OffsetOf(structType, field.Name), field.FieldType))
                return false;
        }
        return true;
    }
    
    #endregion
    #region Create UObject type
    
    protected delegate void ConstructUClass(nint ppClass, nint pClassParams);

    protected SHFunction<ConstructUClass> _ConstructUClass;

    private delegate void ProcessNewlyLoadedUObjects(FName Package, byte bCanProcessNewlyLoadedUObjects);

    private SHFunction<ProcessNewlyLoadedUObjects> _ProcessNewlyLoadedUObjects;
    
    protected static IUClass _superClass;
    protected static IUClass _withinClass;
    protected static Action<nint> _constructor;
    
    internal static UClass** _pStaticClass;
    internal static UClass** _pZConstructClass;

    protected static IUnrealFactory? _factory_Static;
    protected static IFClassParams? _classParams;
    private static ConstructUClass? _ConstructUClass_Static;
    
    internal UnrealClasses.GetPrivateStaticClassBody_UE4? _getPrivateStaticClassBody_UE4;
    internal UnrealClasses.GetPrivateStaticClassBody_UE5? _getPrivateStaticClassBody_UE5;

    protected void SetConstructUClass_Static()
    {
        if (_ConstructUClass_Static == null)
            _ConstructUClass_Static = _ConstructUClass.Wrapper;
    }
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    protected static nint GetSuperClass() => _superClass.Ptr;
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    protected static nint GetWithinClass() => _withinClass.Ptr;
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    protected static nint VTableHelperCallerConstructor(nint helper) => nint.Zero;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    protected static void AddReferencedObjects(nint obj, nint refCollector) {}
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    protected static void InternalConstructor(nint ptr)
    {
        var objectInitializer = _factory_Static!.CreateFObjectInitializer(ptr);
        if (objectInitializer.Obj.Ptr != nint.Zero)
            ((delegate* unmanaged[Stdcall]<nint, void>)_superClass.Constructor)(objectInitializer.Ptr);
    }
    
    // We already construct this before calling UObjectCompiledInDefer/RegisterCompiledInInfo, so no need for lazy initialization
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    internal static nint StaticClass() => (nint)(*_pStaticClass);
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    internal static nint Z_Construct_UClass_CurrentClass()
    {
        if (*_pZConstructClass == null)
            _ConstructUClass_Static!((nint)_pZConstructClass, _classParams!.Ptr);
        return (nint)(*_pZConstructClass);
    }
    
    private readonly object _createClassLock = new();
    
    public bool CreateClass(string Package, string Name, int extraSize, Action<nint>? ObjectConstructor, 
        Action<IUClass> ClassConstructor, IUClass SuperClass, IUClass WithinClass, out IUClass? Out)
    {
        Out = null;
        lock (_createClassLock)
        {
            var packageName = Marshal.StringToHGlobalUni(Package);
            var className = Marshal.StringToHGlobalUni(Name);
            var bIsActor = SuperClass.IsA("Actor");
            var classNameWithPrefix = Marshal.StringToHGlobalUni((bIsActor ? "A" : "U") + Name);
            _pStaticClass = (UClass**)Marshal.AllocHGlobal(sizeof(nint));
            _pZConstructClass = (UClass**)Marshal.AllocHGlobal(sizeof(nint));
            *_pZConstructClass = null;
            _superClass = SuperClass;
            _withinClass = WithinClass;
            _constructor = ObjectConstructor;
            GetPrivateStaticClass(packageName, className, extraSize, SuperClass);
            if ((nint)(*_pStaticClass) == nint.Zero)
            {
                Log.Error($"{nameof(CreateClass)} || \"{Name}\" || GetPrivateStaticClassBody failed!");
                return false;
            }
            if (!TypeFactory.CreateClassParam(Name, extraSize, out _classParams))
            {
                Log.Error($"{nameof(CreateClass)} || \"{Name}\" || Could not construct class param!");
                return false;
            }
            SetConstructUClass_Static();
            RegisterCppClass(packageName, classNameWithPrefix);
            _ProcessNewlyLoadedUObjects.Wrapper(new(), 1);
            Out = Factory.CreateUClass((nint)(*_pStaticClass));
            Out.ObjectFlags |= EObjectFlags.RF_Public;
            ClassConstructor(Out);
            return true;
        }
    }

    public bool CreateClass<TObject>(string? Package, string Name, Action<nint>? ObjectConstructor,
        Action<IUClass>? ClassConstructor, IUClass SuperClass, IUClass WithinClass, out IUClass? Out)
        where TObject : unmanaged
    {
        Out = null;
        if (Marshal.SizeOf<TObject>() < SuperClass.PropertiesSize)
        {
            Log.Error($"{nameof(CreateClass)} || \"{Name}\" || Class is smaller than super class");
            return false;
        }
        var extraSize = Marshal.SizeOf<TObject>() - SuperClass.PropertiesSize;
        var postConstructFailed = false;
        var funcResult = CreateClass(
            Package, Name, extraSize, ObjectConstructor,
            x =>
            {
                var bIsActor = SuperClass.IsA("Actor");
                var structType = typeof(TObject);
                var fields = structType.GetFields();
                foreach (var field in fields)
                {
                    if (!TryAddParameterToStruct((bIsActor ? "A" : "U") + x.NamePrivate, field.Name,
                            (int)Marshal.OffsetOf(structType, field.Name), field.FieldType))
                    {
                        postConstructFailed = true;
                        return;
                    }
                }
                ClassConstructor?.Invoke(x);
            }, SuperClass, WithinClass, out Out);
        return funcResult && !postConstructFailed;
    }
    
    public bool CreateClass<TObject>(string Package, string Name, Action<nint>? ObjectConstructor, IUClass SuperClass,
        IUClass WithinClass, out IUClass? Out) where TObject : unmanaged
        => CreateClass<TObject>(Package, Name, ObjectConstructor, null, SuperClass, WithinClass, out Out);
    #endregion
    
    #region Create UPackage

    // private delegate void ConstructUPackage(nint ppClass, nint pPackageParams);

    // private SHFunction<ConstructUPackage> _ConstructUPackage;

    public bool CreatePackage(string Name, out IUPackage? Package)
    {
        Package = null;
        if (!Classes.GetClassInfoFromName("UPackage", out var upackage))
        {
            Log.Error($"{nameof(CreatePackage)} || UPackage type is not registered");
            return false;
        }
        var newObj = Spawning!.SpawnObject(Name, upackage!, null);
        if (newObj == null) return false;
        Package = Factory.CreateUPackage(newObj.Ptr);
        Package.ObjectFlags |= EObjectFlags.RF_Public;
        Package.PackageFlags |= EPackageFlags.PKG_CompiledIn;
        RegisterBlueprintMethods!.AddPackage(Package);
        return true;
    }
    
    #endregion

    protected abstract void GetPrivateStaticClass(
        nint packageName, 
        nint className,
        int extraSize,
        IUClass superClass);
    protected abstract void RegisterCppClass(nint packageName, nint className);

    public virtual bool IsUE5() => true;
    
    private delegate bool CreateProperty(string Class, string Name, int Offset, out IFProperty? Out);

    private bool AddCBoolParameterBase(string Class, string Name, int Offset, out IFProperty? Out)
    {
        var result = Classes.AddCBoolProperty(Class, Name, Offset, out var OutBase);
        Out = OutBase;
        return result;
    }
    
    private bool AddNameParameterBase(string Class, string Name, int Offset, out IFProperty? Out)
    {
        var result = Classes.AddNameProperty(Class, Name, Offset, out var OutBase);
        Out = OutBase;
        return result;
    }
    
    private bool AddStringParameterBase(string Class, string String, int Offset, out IFProperty? Out)
    {
        var result = Classes.AddStringProperty(Class, String, Offset, out var OutBase);
        Out = OutBase;
        return result;
    }
    
    private bool AddTextParameterBase(string Class, string Text, int Offset, out IFProperty? Out)
    {
        var result = Classes.AddTextProperty(Class, Text, Offset, out var OutBase);
        Out = OutBase;
        return result;
    }
    
    private readonly Dictionary<Type, CreateProperty> TypeToFPropertyField;

    protected BaseUObjectTypeFactory(IUnrealFactory factory, IUnrealMemory memory, IUnrealClasses classes,
        IUnrealObjects objects, BaseTypeFactory typeFactory)
    {
        Factory = factory;
        Memory = memory;
        Classes = classes;
        Objects = objects;
        TypeFactory = typeFactory;

        _factory_Static = Factory;
        
        _ConstructUClass = new();
        _ProcessNewlyLoadedUObjects = new();
        // _ConstructUPackage = new();
        
        TypeToFPropertyField = new()
        {
            { typeof(sbyte), Classes.AddI8Property },
            { typeof(short), Classes.AddI16Property },
            { typeof(int), Classes.AddI32Property },
            { typeof(long), Classes.AddI64Property },
            { typeof(byte), Classes.AddU8Property },
            { typeof(ushort), Classes.AddU16Property },
            { typeof(uint), Classes.AddU32Property },
            { typeof(ulong), Classes.AddU64Property },
            { typeof(float), Classes.AddF32Property },
            { typeof(double), Classes.AddF64Property },
            { typeof(bool), AddCBoolParameterBase },
            { typeof(FName), AddNameParameterBase },
            { typeof(FString), AddStringParameterBase },
            { GameConfig.Instance.GetFText(), AddTextParameterBase },
        };
    }
}

public unsafe class UObjectTypeFactory_UE4 : BaseUObjectTypeFactory
{
    
    private delegate void UObjectCompiledInDefer(nint inRegister, nint inStaticClass, nint name, nint packageName,
        byte bDynamic, nint dynamicPathName, nint inInitSearchableValues);

    private SHFunction<UObjectCompiledInDefer> _UObjectCompiledInDefer; // Add C++ UObject class, UE 4.27
    
    public UObjectTypeFactory_UE4(IUnrealFactory factory, IUnrealMemory memory, IUnrealClasses classes,
        IUnrealObjects objects, BaseTypeFactory typeFactory) : base(factory, memory, classes, objects, typeFactory)
    {
        
        _UObjectCompiledInDefer = new();
    }

    protected override void RegisterCppClass(nint packageName, nint className)
    {
        _UObjectCompiledInDefer.Wrapper(
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&Z_Construct_UClass_CurrentClass), 
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&StaticClass),
            className,
            packageName,
            0,
            nint.Zero,
            nint.Zero
        );
    }

    protected override void GetPrivateStaticClass(
        nint packageName, 
        nint className,
        int extraSize,
        IUClass superClass
        )
    {
        _getPrivateStaticClassBody_UE4!(
            packageName, 
            className, 
            _pStaticClass,
            (nint)(delegate* unmanaged[Stdcall]<void>)(&FunctionPointers.Noop_Void),
            (uint)(superClass.PropertiesSize + extraSize),
            0x10,
            // (uint)(EClassFlags.Intrinsic | EClassFlags.Transient | EClassFlags.Config),
            (uint)(EClassFlags.Intrinsic),
            (ulong)EClassCastFlags.None,
            0,
            (nint)(delegate* unmanaged[Stdcall]<nint, void>)(&InternalConstructor),
            (nint)(delegate* unmanaged[Stdcall]<nint, nint>)(&VTableHelperCallerConstructor),
            (nint)(delegate* unmanaged[Stdcall]<nint, nint, void>)(&AddReferencedObjects),
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&GetSuperClass),
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&GetWithinClass),
            0,
            nint.Zero
        );
    }
    
    public override bool IsUE5() => false;
}

public abstract unsafe class UObjectTypeFactory_UE5Base(IUnrealFactory factory, IUnrealMemory memory,
    IUnrealClasses classes, IUnrealObjects objects, BaseTypeFactory typeFactory)
    : BaseUObjectTypeFactory(factory, memory, classes, objects, typeFactory)
{
    private delegate void RegisterCompiledInInfo(nint inOuterRegister, nint inInnerRegister, nint packageName,
        nint name, nint inInfo, nint inVersionInfo);

    private SHFunction<RegisterCompiledInInfo> _RegisterCompiledInInfo = new(); // Add C++ UObject class, UE 5.0+

    protected override void RegisterCppClass(nint packageName, nint className)
    {
        _RegisterCompiledInInfo.Wrapper(
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&Z_Construct_UClass_CurrentClass), 
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&StaticClass),
            packageName,
            className,
            nint.Zero,
            nint.Zero
        );
    }   
}

public unsafe class UObjectTypeFactory_UE5_Legacy(IUnrealFactory factory, IUnrealMemory memory,
    IUnrealClasses classes, IUnrealObjects objects, BaseTypeFactory typeFactory) 
    : UObjectTypeFactory_UE5Base(factory, memory, classes, objects, typeFactory)
{
    
    protected override void GetPrivateStaticClass(
        nint packageName, 
        nint className,
        int extraSize,
        IUClass superClass
    )
    {
        _getPrivateStaticClassBody_UE5!(
            packageName, 
            className, 
            _pStaticClass,
            (nint)(delegate* unmanaged[Stdcall]<void>)(&FunctionPointers.Noop_Void),
            (uint)(superClass.PropertiesSize + extraSize),
            0x10,
            (uint)EClassFlags.Intrinsic,
            (ulong)EClassCastFlags.None,
            0,
            (nint)(delegate* unmanaged[Stdcall]<nint, void>)(&InternalConstructor),
            (nint)(delegate* unmanaged[Stdcall]<nint, nint>)(&VTableHelperCallerConstructor),
            (nint)(delegate* unmanaged[Stdcall]<nint, nint, void>)(&AddReferencedObjects),
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&GetSuperClass),
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&GetWithinClass)
        );
    }
}

public unsafe class UObjectTypeFactory_UE5(IUnrealFactory factory, IUnrealMemory memory,
    IUnrealClasses classes, IUnrealObjects objects, BaseTypeFactory typeFactory) 
    : UObjectTypeFactory_UE5Base(factory, memory, classes, objects, typeFactory)
{

    private struct FUObjectCppClassStaticFunctions
    {
        public nint AddReferencedObjects;
    }

    private static FUObjectCppClassStaticFunctions* pStaticFunctions;
    
    protected override void GetPrivateStaticClass(
        nint packageName, 
        nint className,
        int extraSize,
        IUClass superClass
    )
    {
        if (pStaticFunctions == null)
        {
            pStaticFunctions = (FUObjectCppClassStaticFunctions*)Marshal.AllocHGlobal(sizeof(FUObjectCppClassStaticFunctions));
            pStaticFunctions->AddReferencedObjects =
                (nint)(delegate* unmanaged[Stdcall]<nint, nint, void>)(&AddReferencedObjects);
        }
        
        _getPrivateStaticClassBody_UE5!(
            packageName, 
            className, 
            _pStaticClass,
            (nint)(delegate* unmanaged[Stdcall]<void>)(&FunctionPointers.Noop_Void),
            (uint)(superClass.PropertiesSize + extraSize),
            0x10,
            (uint)EClassFlags.Intrinsic,
            (ulong)EClassCastFlags.None,
            0,
            (nint)(delegate* unmanaged[Stdcall]<nint, void>)(&InternalConstructor),
            (nint)(delegate* unmanaged[Stdcall]<nint, nint>)(&VTableHelperCallerConstructor),
            (nint)pStaticFunctions,
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&GetSuperClass),
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&GetWithinClass)
        );
    }
}