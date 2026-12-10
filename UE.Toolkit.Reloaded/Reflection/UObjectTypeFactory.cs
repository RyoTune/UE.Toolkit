using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionParam;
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
    
    protected delegate void ConstructUClass(nint ppClass, nint pClassParams);

    protected SHFunction<ConstructUClass> _ConstructUClass;

    private delegate void ProcessNewlyLoadedUObjects(FName Package, byte bCanProcessNewlyLoadedUObjects);

    private SHFunction<ProcessNewlyLoadedUObjects> _ProcessNewlyLoadedUObjects;
    
    protected IUnrealFactory Factory { get; }
    protected IUnrealMemory Memory { get; }
    protected IUnrealClasses Classes { get; }
    protected BaseTypeFactory TypeFactory { get; }
    
    protected static IUClass _superClass;
    protected static IUClass _withinClass;
    protected static Action<nint> _constructor;
    
    internal static UClass** _pStaticClass;
    internal static UClass** _pZConstructClass;

    protected static IUnrealFactory? _factory_Static;
    protected static IUnrealClasses? _classes_Static;
    protected static IFClassParams? _classParams;
    private static ConstructUClass? _ConstructUClass_Static;
    
    internal UnrealClasses.GetPrivateStaticClassBody_UE4? _getPrivateStaticClassBody_UE4;
    internal UnrealClasses.GetPrivateStaticClassBody_UE5? _getPrivateStaticClassBody_UE5;
    
    internal static Dictionary<Type, Func<nint, object>>? CopyToCSharpParam;
    internal static Dictionary<Type, Action<nint, object>>? TypeToFuncParam;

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
    
    protected readonly object _createClassLock = new();

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    internal static void execCSharpFunction(nint pObject, nint pFrame, nint returnValue)
    {
        var Object = _factory_Static!.CreateUObject(pObject);
        var Frame = _factory_Static!.CreateFFrame(pFrame);
        var ufunction = Frame.CurrentNativeFunction;
        if (ufunction == null)
        {
            Log.Error($"{nameof(execCSharpFunction)} || FFrame->CurrentNativeFunction must be non-null for Toolkit blueprint methods!");
            return;
        }
        var funcName = ufunction.NamePrivate.ToString();
        var callback = _classes_Static!.GetToolkitBlueprintFunction(Object.ClassPrivate, funcName);
        if (callback == null)
        {
            Log.Error($"{nameof(execCSharpFunction)} || Could not find the C# function for \"{funcName}\"");
            return;
        }
        var scratch = Marshal.AllocHGlobal(ufunction.ParamSize);
        var invokeParams = new object[ufunction.HasReturnValue() ? ufunction.ParamCount - 1 : ufunction.ParamCount];
        var funcParams = callback.Method.GetParameters();
        var paramTypes = funcParams.Select(
            x => x.ParameterType.IsByRef ? x.ParameterType.GetElementType()! : x.ParameterType)
            .ToArray();
        var outParmOffset = Enumerable.Repeat(-1, invokeParams.Length).ToArray();
        var outParmAddr = Enumerable.Repeat(nint.Zero, invokeParams.Length).ToArray();
        IFProperty? returnProp = null;
        foreach (var (index, field) in ufunction.ChildProperties.Select((x, i) => (i, x)))
        {
            var prop = _factory_Static!.CreateFProperty(field.Ptr);
            if (prop.PropertyFlags.HasFlag(EPropertyFlags.CPF_ReturnParm))
            {
                returnProp = prop;
                break;
            }
            var ptr = scratch + prop.Offset_Internal;
            if (prop.PropertyFlags.HasFlag(EPropertyFlags.CPF_OutParm))
            {
                outParmOffset[index] = prop.Offset_Internal;
                Frame.MostRecentPropertyAddress = nint.Zero;
            }
            if (Frame.Code == nint.Zero)
            {
                var currField = Frame.PropertyChainForCompiledIn;
                Frame.PropertyChainForCompiledIn = currField!.Next;
                FFrame_StepExplicit_Static!(pFrame, ptr, currField.Ptr);
            }
            else FFrame_Step(pFrame, pObject, ptr);
            
            if (prop.PropertyFlags.HasFlag(EPropertyFlags.CPF_OutParm))
                outParmAddr[index] = Frame.MostRecentPropertyAddress;
            
            if (!CopyToCSharpParam!.TryGetValue(paramTypes[index], out var cb))
            {
                Log.Error($"{nameof(execCSharpFunction)} || No copy to parameter method for \"{paramTypes[index].FullName}\" is available");
                Marshal.FreeHGlobal(scratch);
                return;
            }
            invokeParams[index] = cb(ptr);
        }
        if (Frame.Code != nint.Zero) Frame.Code++;
        var result = callback.DynamicInvoke(invokeParams);
        
        // Copy by-reference parameters
        for (var i = 0; i < invokeParams.Length; i++)
        {
            if (outParmOffset[i] != -1)
            {
                if (TypeToFuncParam!.TryGetValue(paramTypes[i], out var cb3))
                {
                    cb3(outParmAddr[i], invokeParams[i]);
                }
                else
                {
                    Log.Error($"{nameof(execCSharpFunction)} || No copy to out parameter value type \"{paramTypes[i].FullName}\" is available");
                    Marshal.FreeHGlobal(scratch);
                    return;
                }
            }
        }
        
        // Return value
        if (returnProp == null)
        {
            Marshal.FreeHGlobal(scratch);
            return;
        }
        if (TypeToFuncParam!.TryGetValue(callback.Method.ReturnType, out var cb2)) cb2(returnValue, result!);
        else Log.Error($"{nameof(execCSharpFunction)} || No copy to return value type \"{callback.Method.ReturnType.FullName}\" is available");
        Marshal.FreeHGlobal(scratch);
    }
    
    // [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void FFrame_Step(nint pFrame, nint pObject, nint returnValue)
    {
        var Frame = _factory_Static!.CreateFFrame(pFrame);
        var opcode = Frame.Code;
        Frame.Code++;
        ((delegate* unmanaged[Stdcall]<nint, nint, nint, void>)((nint*)GNatives)[opcode])(pFrame, pObject, returnValue);
    }
    
    private static UnrealClasses.FFrame_StepExplicitProperty? FFrame_StepExplicit_Static;

    internal void SetStepExplicitStatic(UnrealClasses.FFrame_StepExplicitProperty func)
        => FFrame_StepExplicit_Static ??= func;
    
    private static nint GNatives;

    protected BaseUObjectTypeFactory(IUnrealFactory factory, IUnrealMemory memory, IUnrealClasses classes, BaseTypeFactory typeFactory)
    {
        Factory = factory;
        Memory = memory;
        Classes = classes;
        TypeFactory = typeFactory;

        _factory_Static = Factory;
        _classes_Static = Classes;
        
        _ConstructUClass = new();
        _ProcessNewlyLoadedUObjects = new();
        
        Project.Scans.AddScan("GNatives", x => GNatives = x);
        
        CopyToCSharpParam = new()
        {
            { typeof(sbyte), x => *(sbyte*)x },
            { typeof(short), x => *(short*)x },
            { typeof(int), x => *(int*)x },
            { typeof(long), x => *(long*)x },
            { typeof(byte), x => *(byte*)x },
            { typeof(ushort), x => *(ushort*)x },
            { typeof(uint), x => *(uint*)x },
            { typeof(ulong), x => *(ulong*)x },
            { typeof(float), x => *(float*)x },
            { typeof(double), x => *(double*)x },
            { typeof(bool), x => *(bool*)x },
            { typeof(FName), x => *(FName*)x },
            { typeof(FString), x => *(FString*)x },
            { GameConfig.Instance.GetFText(), x => *(nint*)x },
        };

        TypeToFuncParam = new()
        {
            { typeof(sbyte), (ret, val) => *(byte*)ret = (byte)val },
            { typeof(short), (ret, val) => *(short*)ret = (short)val },
            { typeof(int), (ret, val) => *(int*)ret = (int)val },
            { typeof(long), (ret, val) => *(long*)ret = (long)val },
            { typeof(byte), (ret, val) => *(byte*)ret = (byte)val },
            { typeof(ushort), (ret, val) => *(ushort*)ret = (ushort)val },
            { typeof(uint), (ret, val) => *(uint*)ret = (uint)val },
            { typeof(ulong), (ret, val) => *(ulong*)ret = (ulong)val },
            { typeof(float), (ret, val) => *(float*)ret = (float)val },
            { typeof(double), (ret, val) => *(double*)ret = (double)val },
            { typeof(bool), (ret, val) => *(bool*)ret = (bool)val },
        };
    }

    public bool CreateClass(
        string Name,
        int extraSize,
        Action<nint> ObjectConstructor,
        Action<IUClass> ClassConstructor,
        IUClass SuperClass,
        IUClass WithinClass,
        out IUClass? Out)
    {
        Out = null;
        lock (_createClassLock)
        {
            var packageName = Marshal.StringToHGlobalUni(Classes.GetPackageNameToUObjectKey());
            var className = Marshal.StringToHGlobalUni(Name);
            var classNameWithPrefix = Marshal.StringToHGlobalUni("U" + Name);
            _pStaticClass = (UClass**)Marshal.AllocHGlobal(sizeof(nint));
            _pZConstructClass = (UClass**)Marshal.AllocHGlobal(sizeof(nint));
            *_pZConstructClass = null;
            _superClass = SuperClass;
            _withinClass = WithinClass;
            _constructor = ObjectConstructor;
            GetPrivateStaticClass(packageName, className, extraSize, SuperClass);
            if ((nint)(*_pStaticClass) == nint.Zero)
            {
                Log.Error($"{nameof(CreateClass)} || GetPrivateStaticClassBody failed!");
                return false;
            }
            if (!TypeFactory.CreateClassParam(Name, extraSize, out _classParams))
            {
                Log.Error($"{nameof(CreateClass)} || Could not construct class param!");
                return false;
            }
            SetConstructUClass_Static();
            RegisterCppClass(packageName, classNameWithPrefix);
            _ProcessNewlyLoadedUObjects.Wrapper(new(), 1);
            Out = Factory.CreateUClass((nint)(*_pStaticClass));
            ClassConstructor(Out);
            return true;
        }
    }

    protected abstract void GetPrivateStaticClass(
        nint packageName, 
        nint className,
        int extraSize,
        IUClass superClass);
    protected abstract void RegisterCppClass(nint packageName, nint className);

    public virtual bool IsUE5() => true;
}

public unsafe class UObjectTypeFactory_UE4 : BaseUObjectTypeFactory
{
    
    private delegate void UObjectCompiledInDefer(nint inRegister, nint inStaticClass, nint name, nint packageName,
        byte bDynamic, nint dynamicPathName, nint inInitSearchableValues);

    private SHFunction<UObjectCompiledInDefer> _UObjectCompiledInDefer; // Add C++ UObject class, UE 4.27
    
    public UObjectTypeFactory_UE4(IUnrealFactory factory,
        IUnrealMemory memory,
        IUnrealClasses classes,
        BaseTypeFactory typeFactory) : base(factory, memory, classes, typeFactory)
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

public unsafe class UObjectTypeFactory_UE5 : BaseUObjectTypeFactory
{
    private delegate void RegisterCompiledInInfo(nint inOuterRegister, nint inInnerRegister, nint packageName,
        nint name, nint inInfo, nint inVersionInfo);

    private SHFunction<RegisterCompiledInInfo> _RegisterCompiledInInfo; // Add C++ UObject class, UE 5.0+
    
    public UObjectTypeFactory_UE5(IUnrealFactory factory,
        IUnrealMemory memory,
        IUnrealClasses classes,
        BaseTypeFactory typeFactory) : base(factory, memory, classes, typeFactory)
    {
        _RegisterCompiledInInfo = new();
    }
    
    protected override void RegisterCppClass(nint packageName, nint className)
    {
        _RegisterCompiledInInfo.Wrapper(
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&Z_Construct_UClass_CurrentClass), 
            (nint)(delegate* unmanaged[Stdcall]<nint>)(&StaticClass),
            className,
            packageName,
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