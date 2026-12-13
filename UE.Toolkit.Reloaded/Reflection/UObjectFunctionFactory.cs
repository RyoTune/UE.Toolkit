using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common.GameConfigs;
using UE.Toolkit.Reloaded.Unreal;

namespace UE.Toolkit.Reloaded.Reflection;

public unsafe class UObjectFunctionFactory
{
    
    private IUnrealFactory Factory { get; }
    private UnrealClasses Classes { get; }
    internal IUnrealSpawning? Spawning { get; set; }
    private BasePropertyFactory PropertyFactory { get; }
    private IRegisterBlueprintMethods RegisterBlueprintMethods { get; }
    
    private static IUnrealFactory? _factoryStatic;
    private static IUnrealClasses? _classesStatic;
    
    internal static Dictionary<Type, Func<nint, object>>? CopyToCSharpParam;
    internal static Dictionary<Type, Action<nint, object>>? TypeToFuncParam;
    
    private delegate bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out);

    private readonly Dictionary<Type, CreateParameter> TypeToFPropertyParam;
    
    private bool TryAddParameterToFunction(IUFunction Func, string Name, Type Type, PropertyFuncParam Flags)
    {
        if (TypeToFPropertyParam.TryGetValue(Type, out var callback))
        {
            callback(Func, Name, Flags, out _);
            return true;
        }
        Log.Error($"{nameof(TryAddParameterToFunction)} || Could not determine the FProperty type for \"{Name}\" ({Type.FullName})");
        return false;
    }

    private static bool GetDelegateParameters(Delegate del, bool bIsStatic, out ParameterInfo[] result)
    {
        result = null;
        var delParams = del.Method.GetParameters();
        if (!bIsStatic && delParams.Length < 1) return false;
        result = bIsStatic ? delParams : delParams[1..];
        return true; 
    }

    private static bool TryGetUFunction(IFFrame frame, out IUFunction? func)
    {
        // Native call
        func = frame.CurrentNativeFunction;
        if (func != null) return true;
        // Get funcptr from blueprint code
        if (frame.Code == nint.Zero) return false;
        var pFunc = *(nint*)(frame.Code - 8);
        func = pFunc != nint.Zero ? _factoryStatic!.CreateUFunction(pFunc) : null;
        return func != null;
    }
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    internal static void execCSharpFunction(nint pObject, nint pFrame, nint returnValue)
    {
        var Object = _factoryStatic!.CreateUObject(pObject);
        var Frame = _factoryStatic!.CreateFFrame(pFrame);
        if (!TryGetUFunction(Frame, out var ufunction))
        {
            Log.Error($"{nameof(execCSharpFunction)} || Could not find the UFunction! The game will likely crash or freeze.");
            return;
        }
        var funcName = ufunction.NamePrivate.ToString();
        var callback = _classesStatic!.GetToolkitBlueprintFunction(Object.ClassPrivate, funcName);
        if (callback == null)
        {
            Log.Error($"{nameof(execCSharpFunction)} || Could not find the C# function for \"{funcName}\"");
            return;
        }
        var scratch = Marshal.AllocHGlobal(ufunction.ParamSize);
        var bIsStatic = ufunction.IsStatic();
        var invokeParamLen = ufunction.HasReturnValue() ? ufunction.ParamCount - 1 : ufunction.ParamCount;
        var invokeParams = new object[bIsStatic ? invokeParamLen : invokeParamLen + 1];
        if (!GetDelegateParameters(callback, bIsStatic, out var funcParams))
        {
            Log.Error($"{nameof(execCSharpFunction)} || Non-static methods must have at least one parameter for owning UObject");
            return;
        }
        
        var paramTypes = funcParams.Select(
            x => x.ParameterType.IsByRef ? x.ParameterType.GetElementType()! : x.ParameterType)
            .ToArray();
        var outParmOffset = Enumerable.Repeat(-1, invokeParamLen).ToArray();
        var outParmAddr = Enumerable.Repeat(nint.Zero, invokeParamLen).ToArray();
        IFProperty? returnProp = null;
        foreach (var (index, field) in ufunction.ChildProperties.Select((x, i) => (i, x)))
        {
            var prop = _factoryStatic!.CreateFProperty(field.Ptr);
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
                FFrame_StepExplicitProperty_Static!(pFrame, ptr, currField.Ptr);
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
            invokeParams[bIsStatic ? index : index + 1] = cb(ptr);
        }
        if (Frame.Code != nint.Zero) Frame.Code++;
        if (!bIsStatic)
        {
            var thisArg = callback.Method.GetParameters()[0];
            if (thisArg.ParameterType.IsPointer || thisArg.ParameterType == typeof(nint))
                invokeParams[0] = pObject;
            else if (thisArg.ParameterType == typeof(IUObject))
                invokeParams[0] = _factoryStatic!.CreateUObject(pObject);
        }
        var result = callback.DynamicInvoke(invokeParams);
        
        // Copy by-reference parameters
        for (var i = 0; i < invokeParamLen; i++)
        {
            if (outParmOffset[i] != -1)
            {
                if (TypeToFuncParam!.TryGetValue(paramTypes[i], out var cb3))
                {
                    cb3(outParmAddr[i], invokeParams[bIsStatic ? i : i + 1]);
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
    
    private static void FFrame_Step(nint pFrame, nint pObject, nint returnValue)
    {
        var Frame = _factoryStatic!.CreateFFrame(pFrame);
        var opcode = *(byte*)Frame.Code;
        Frame.Code++;
        ((delegate* unmanaged[Stdcall]<nint, nint, nint, void>)((nint*)GNatives)[opcode])(pObject, pFrame, returnValue);
    }
    
    private static FFrame_StepExplicitProperty? FFrame_StepExplicitProperty_Static;
    
    public bool AddBlueprintMethod(string Class, string Name, Delegate Delegate)
    {
        FFrame_StepExplicitProperty_Static ??= _FFrame_StepExplicitProperty.Wrapper;
        // Get Function/target class and create new function object
        if (!_classesStatic!.GetClassInfoFromName("UFunction", out var funcClass))
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || could not find class info for UFunction");
            return false;
        }
        if (!_classesStatic!.GetClassInfoFromName(Class, out var parentClass))
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Could not find class info for {Class}");
            return false;
        }
        var funcObj = Spawning!.SpawnObject(Name, funcClass!, parentClass!);
        if (funcObj == null)
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Could not create the UFunction instance");
            return false;
        }
        var newFunc = Factory.CreateUFunction(funcObj.Ptr);
        // required for FGlobalImportStore::FindAllScriptObjects to register the function globally
        newFunc.ObjectFlags |= EObjectFlags.RF_Public | EObjectFlags.RF_Transient;
        
        PropertyFactory.LinkToFunctionList(newFunc, parentClass);
        
        // Add parameters
        var attrib = Delegate.Method.GetCustomAttribute(typeof(UFunctionAttribute));
        var flags = ((UFunctionAttribute)attrib)?.PropertyFunction ?? PropertyFunction.None;
        if (!GetDelegateParameters(Delegate, 
                attrib != null && flags.HasFlag(PropertyFunction.Static), 
                out var delegateParams))
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Non-static methods must have at least one parameter for the owning UObject");
            return false;
        }
        if (!flags.HasFlag(PropertyFunction.Static))
        {
            var thisArg = Delegate.Method.GetParameters()[0];
            if (
                thisArg.ParameterType != typeof(nint) &&
                thisArg.ParameterType != typeof(IUObject) && 
                !thisArg.ParameterType.IsPointer)
            {
                Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || This argument for non-static method must be either a nint, IUObject or a pointer type");
                return false;          
            }   
        }
        foreach (var param in delegateParams)
        {
            var paramFlags = param.ParameterType.IsByRef ? PropertyFuncParam.RefParam : PropertyFuncParam.None;
            var paramType = param.ParameterType.IsByRef ? param.ParameterType.GetElementType() : param.ParameterType;
            if (!TryAddParameterToFunction(newFunc, param.Name, paramType, paramFlags)) 
                return false;   
        }
        if (Delegate.Method.ReturnType != typeof(void)
            && !TryAddParameterToFunction(newFunc, "ReturnValue", Delegate.Method.ReturnType, PropertyFuncParam.Return))
            return false;
        
        // Setup properties
        newFunc.FunctionFlags = EFunctionFlags.FUNC_Final | EFunctionFlags.FUNC_Native | EFunctionFlags.FUNC_Public | EFunctionFlags.FUNC_BlueprintCallable;
        if (attrib != null)
        {
            if (flags.HasFlag(PropertyFunction.Pure)) newFunc.FunctionFlags |= EFunctionFlags.FUNC_BlueprintPure;
            if (flags.HasFlag(PropertyFunction.Static)) newFunc.FunctionFlags |= EFunctionFlags.FUNC_Static;
            if (flags.HasFlag(PropertyFunction.Virtual)) newFunc.FunctionFlags &= ~EFunctionFlags.FUNC_Final;
            if (flags.HasFlag(PropertyFunction.Const)) newFunc.FunctionFlags |= EFunctionFlags.FUNC_Const;
        }
        if (newFunc.ChildProperties.Any(x =>
                Factory.CreateFProperty(x.Ptr).PropertyFlags.HasFlag(EPropertyFlags.CPF_OutParm)))
            newFunc.FunctionFlags |= EFunctionFlags.FUNC_HasOutParms;
        if (newFunc.ChildProperties.Any(x =>
                Factory.CreateFProperty(x.Ptr).ClassPrivate.Name == "StructProperty"))
            newFunc.FunctionFlags |= EFunctionFlags.FUNC_HasDefaults;
        newFunc.PropertiesSize = newFunc.GetTotalParameterSize();
        newFunc.MinAlignment = 1; // this is always 1
        newFunc.ParamCount = newFunc.ChildProperties.Count();
        var bHasReturnValue = false;
        foreach (var (index, field) in newFunc.ChildProperties.Select((x, i) => (i, x)))
        {
            var prop = Factory.CreateFProperty(field.Ptr);
            if (!prop.PropertyFlags.HasFlag(EPropertyFlags.CPF_ReturnParm)) continue;
            if (bHasReturnValue)
            {
                Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Cannot have more than one return parameter in your function");
                return false;
            }

            if (index != newFunc.ParamCount - 1)
            {
                Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Return value must be the last parameter");
                return false;                   
            }
            bHasReturnValue = true;
        }
        var lastProp = newFunc.ChildProperties.Any() ? Factory.CreateFProperty(newFunc.ChildProperties.Last().Ptr) : null;
        newFunc.ParamSize = newFunc.GetTotalParameterSize();
        newFunc.ReturnValueOffset = bHasReturnValue ? lastProp.Offset_Internal : 0xffff;
        newFunc.FunctionPtr = (nint)(delegate* unmanaged[Stdcall]<nint, nint, nint, void>)(&execCSharpFunction);
        // Bind C# delegate to function
        var className = parentClass.NamePrivate.ToString();
        Classes.ToolkitBPFunctions.TryAdd(className, []);
        Classes.ToolkitBPFunctions[className][Name] = Delegate;
        return true;
    }
    
    internal delegate void FFrame_StepExplicitProperty(nint frame, nint result, nint property);
    internal SHFunction<FFrame_StepExplicitProperty> _FFrame_StepExplicitProperty;
    
    private static nint GNatives;

    public void CallRegisterBlueprintMethods() => RegisterBlueprintMethods.Register();

    internal UObjectFunctionFactory(UnrealClasses classes, IUnrealFactory factory, BasePropertyFactory propertyFactory,
        IRegisterBlueprintMethods registerBlueprintMethods)
    {
        Project.Scans.AddScan("GNatives", x => GNatives = x);
        Factory = factory;
        _factoryStatic = Factory;
        Classes = classes;
        _classesStatic = Classes;
        PropertyFactory = propertyFactory;
        RegisterBlueprintMethods = registerBlueprintMethods;
        
        _FFrame_StepExplicitProperty = new();
        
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
            /*
            { typeof(FString), x =>
            {
                var str = (FString*)x;
                str->Data.AllocatorInstance = null;
                str->Data.ArrayNum = 0;
                str->Data.ArrayMax = 0;
            }},
            */
            { GameConfig.Instance.GetFText(), x => *(nint*)x },
        };
        
        TypeToFPropertyParam = new()
        {
            { typeof(sbyte), Classes.AddI8Parameter },
            { typeof(short), Classes.AddI16Parameter },
            { typeof(int), Classes.AddI32Parameter },
            { typeof(long), Classes.AddI64Parameter },
            { typeof(byte), Classes.AddU8Parameter },
            { typeof(ushort), Classes.AddU16Parameter },
            { typeof(uint), Classes.AddU32Parameter },
            { typeof(ulong), Classes.AddU64Parameter },
            { typeof(float), Classes.AddF32Parameter },
            { typeof(double), Classes.AddF64Parameter },
            { typeof(bool), Classes.AddCBoolParameter },
            { typeof(FName), Classes.AddNameParameter },
            { typeof(FString), Classes.AddStringParameter },
            { GameConfig.Instance.GetFText(), Classes.AddTextParameter },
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
            { typeof(FName), (ret, val) => *(FName*)ret = (FName)val },
        };
    }
}

public interface IRegisterBlueprintMethods
{
    void Register();   
}

public class RegisterBlueprintMethodsIoStore : IRegisterBlueprintMethods
{
    private nint GlobalImportStore;
    
    private delegate void FGlobalImportStore_FindAllScriptObjects(nint self);
    
    private SHFunction<FGlobalImportStore_FindAllScriptObjects> _FGlobalImportStore_FindAllScriptObjects;

    private void FGlobalImportStore_FindAllScriptObjectsImpl(nint self)
    {
        if (GlobalImportStore == nint.Zero)
            GlobalImportStore = self;
        // Log.Information($"FGlobalImportStore::FindAllScriptObjects(0x{self:x})");
        _FGlobalImportStore_FindAllScriptObjects.Hook.OriginalFunction(self);
    }
    
    public void Register()
    {
        // if FindAllScriptObjects hasn't been called before, then no need to call it here since the game will do it
        if (GlobalImportStore != nint.Zero)
            _FGlobalImportStore_FindAllScriptObjects.Wrapper(GlobalImportStore);
    }

    public RegisterBlueprintMethodsIoStore()
    {
        _FGlobalImportStore_FindAllScriptObjects = new(FGlobalImportStore_FindAllScriptObjectsImpl);
    }
}

/*
public class RegisterBlueprintMethodsLegacy : IRegisterBlueprintMethods
{
    
}
*/