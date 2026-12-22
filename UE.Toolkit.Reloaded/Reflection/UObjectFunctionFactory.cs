using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common;
using UE.Toolkit.Reloaded.Common.GameConfigs;
using UE.Toolkit.Reloaded.Unreal;

namespace UE.Toolkit.Reloaded.Reflection;

public unsafe class UObjectFunctionFactory
{
    
    private IUnrealFactory Factory { get; }
    private UnrealClasses Classes { get; }
    private IUnrealMemory Memory { get; }
    private IUnrealObjects Objects { get; }
    internal IUnrealSpawning? Spawning { get; set; }
    private BasePropertyFactory PropertyFactory { get; }
    private IRegisterBlueprintMethods RegisterBlueprintMethods { get; }
    
    private static IUnrealFactory? _factoryStatic;
    private static IUnrealClasses? _classesStatic;
    private static IUnrealMemory? _memoryStatic;
    
    private abstract class ToolkitFunctionParamBase
    {
        public abstract object CopyToCSharpParam(nint ptr);

        public abstract bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out);

        public abstract bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out);

        public abstract void TypeToFuncParam(nint ptr, object obj);

        public virtual void FreeParam(object obj) {}
    }

    private abstract class ToolkitFunctionParamBaseCopy<TType>
        : ToolkitFunctionParamBase
        where TType : unmanaged
    {
        public override object CopyToCSharpParam(nint ptr) => *(TType*)ptr;
        
        public override void TypeToFuncParam(nint ret, object val) => *(TType*)ret = (TType)val;
    }

    private class ToolkitFunctionParamSByte : ToolkitFunctionParamBaseCopy<sbyte>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddI8Parameter(function, Name, ParamType, out Out);

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddI8Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamShort : ToolkitFunctionParamBaseCopy<short>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddI16Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddI16Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamInt : ToolkitFunctionParamBaseCopy<int>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddI32Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddI32Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamLong : ToolkitFunctionParamBaseCopy<long>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddI64Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddI64Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamByte : ToolkitFunctionParamBaseCopy<byte>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddU8Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddU8Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamUShort : ToolkitFunctionParamBaseCopy<ushort>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddU16Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddU16Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamUInt : ToolkitFunctionParamBaseCopy<uint>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddU32Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddU32Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamULong : ToolkitFunctionParamBaseCopy<ulong>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddU64Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddU64Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamFloat : ToolkitFunctionParamBaseCopy<float>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddF32Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddF32Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamDouble : ToolkitFunctionParamBaseCopy<double>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddF64Parameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddF64Property(Name, Offset, out Out);
    }
    
    private class ToolkitFunctionParamCBool : ToolkitFunctionParamBaseCopy<bool>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddCBoolParameter(function, Name, ParamType, out Out);

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
        {
            var result = _classesStatic!.AddCBoolProperty(Name, Offset, out var cOut);
            Out = cOut;
            return result;
        }
    }

    private class ToolkitFunctionParamBitBool(int bit) : ToolkitFunctionParamBase
    {
        private int Bit { get; } = bit;

        public override object CopyToCSharpParam(nint ptr) => (*(byte*)ptr & (1 << Bit)) != 0;

        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
            => _classesStatic!.AddBitBoolParameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
        {
            var result = _classesStatic!.AddBitBoolProperty(Name, Offset, Bit, out var cOut);
            Out = cOut;
            return result;
        }
        
        public override void TypeToFuncParam(nint ret, object val) 
            => *(byte*)ret = (byte)(((bool)val ? 1 << Bit : 0) | *(byte*)ret & ~(1 << Bit));
    }
    
    private class ToolkitFunctionParamName : ToolkitFunctionParamBaseCopy<FName>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddNameParameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddNameProperty(Name, Offset, out Out);
    }

    private class ToolkitFunctionParamString : ToolkitFunctionParamBaseCopy<FString>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddStringParameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddStringProperty(Name, Offset, out Out);

        public override void FreeParam(object obj)
        {
            var pAlloc = ((FString)obj).Data.AllocatorInstance;
            if (pAlloc != null) _memoryStatic!.Free((nint)pAlloc);
        }
    }
    
    private class ToolkitFunctionParamText : ToolkitFunctionParamBaseCopy<nint>
    {
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddTextParameter(function, Name, ParamType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => _classesStatic!.AddTextProperty(Name, Offset, out Out);
    }

    private abstract class ToolkitFunctionParamByValueType(Type valueType) : ToolkitFunctionParamBase
    {
        protected Type ValueType { get; } = valueType;
        
        protected int _sizeOf = -1;

        protected virtual int SizeOf
        {
            get
            {
                // Must be the same SizeOf as what we pass into type reflection
                if (_sizeOf == -1) _sizeOf = Marshal.SizeOf(ValueType);
                return _sizeOf;
            }
        }
        
        public override object CopyToCSharpParam(nint ptr)
        {
            var instance = Activator.CreateInstance(ValueType)!;
            var handle = GCHandle.Alloc(instance, GCHandleType.Pinned);
            NativeMemory.Copy((void*)ptr, (void*)handle.AddrOfPinnedObject(), (nuint)SizeOf);
            handle.Free();
            return instance;
        }

        public override void TypeToFuncParam(nint ptr, object obj)
        {
            var handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
            NativeMemory.Copy((void*)handle.AddrOfPinnedObject(), (void*)ptr, (nuint)SizeOf);
            handle.Free();
        }
    }
    
    // For handling cases where a struct function parameter is passed by-value
    private class ToolkitFunctionParamStruct(Type structType, Action<object>? freeCb = null) : ToolkitFunctionParamByValueType(structType)
    {
        private Action<object>? FreeCb { get; } = freeCb;

        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out)
            => _classesStatic!.AddStructParameter(function, Name, ParamType, ValueType, out Out);

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
        {
            var result = _classesStatic!.AddStructProperty(Name, ValueType.Name, Offset, out var cOut);
            Out = cOut;
            return result;
        }

        public override void FreeParam(object obj) => FreeCb?.Invoke(obj);
    }

    private abstract class ToolkitFunctionParamObjectBase<TInterface>(Type objectType) : ToolkitFunctionParamBase
        where TInterface : IPtr
    {
        protected Type? ObjectType { get; } = objectType != typeof(TInterface) ? objectType : null;

        public override object CopyToCSharpParam(nint ptr)
            => ObjectType != null ? *(nint*)ptr : _factoryStatic!.CreateUObject(*(nint*)ptr);

        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddObjectParameter(function, Name, ParamType,
            ObjectType, out Out);
        
        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
        {
            var objNameFull = ObjectType?.Name ?? "UObject";
            var objName = objNameFull.EndsWith("_Repr") ? objNameFull[..^5] : objNameFull;
            var result = _classesStatic!.AddObjectProperty(Name, objName, Offset, out var cOut);
            Out = cOut;
            return result;
        }

        public override void TypeToFuncParam(nint ptr, object obj)
        {
            if (ObjectType != null) *(nint*)ptr = (nint)obj;
            else *(nint*)ptr = ((TInterface)obj).Ptr;
        }   
    }

    private class ToolkitFunctionParamObject(Type objectType)
        : ToolkitFunctionParamObjectBase<IUObject>(objectType);

    private class ToolkitFunctionParamClass()
        : ToolkitFunctionParamObjectBase<IUClass>(typeof(IUClass))
    {
        public override object CopyToCSharpParam(nint ptr)
            => ObjectType != null ? *(nint*)ptr : _factoryStatic!.CreateUClass(*(nint*)ptr);

        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out) => _classesStatic!.AddClassParameter(function, Name, ParamType, out Out);

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => throw new NotSupportedException();
    }

    private abstract class ToolkitFunctionParamBaseWithGenerics : ToolkitFunctionParamBase
    {
        protected bool CreateUnlinkedProperty(Type type, string name, int offset, out IFProperty? Out)
        {
            Out = null;
            if (!TryGetToolkitParam(type, out var innerParam)) return false;
            return innerParam!.CreateUnlinkedProperty("Inner", 0, out Out);
        }
    }

    private class ToolkitFunctionParamArray(Type arrayType) : ToolkitFunctionParamBaseWithGenerics
    {
        private Type ArrayType { get; } = arrayType;
        
        public override object CopyToCSharpParam(nint ptr)
        {
            var instance = Activator.CreateInstance(ArrayType)!;
            var handle = GCHandle.Alloc(instance, GCHandleType.Pinned);
            NativeMemory.Copy((void*)ptr, (void*)handle.AddrOfPinnedObject(), (nuint)sizeof(TArray<byte>));
            handle.Free();
            return instance;
        }

        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out)
        {
            Out = null;
            if (!CreateUnlinkedProperty(ArrayType.GetGenericArguments()[0], "Inner", 0, out var InnerProp))
                return false;
            return _classesStatic!.AddArrayParameter(function, Name, ParamType, InnerProp!, out Out);
        }

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => throw new NotSupportedException(); // TODO: Support nested arrays 

        public override void TypeToFuncParam(nint ptr, object obj)
        {
            var handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
            NativeMemory.Copy((void*)handle.AddrOfPinnedObject(), (void*)ptr, (nuint)sizeof(TArray<byte>));
            handle.Free();
        }

        public override void FreeParam(object obj)
        {
            var handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
            var pAlloc = ((TArray<byte>*)handle.AddrOfPinnedObject())->AllocatorInstance;
            if (pAlloc != null) _memoryStatic!.Free((nint)pAlloc);
            handle.Free();
        }
    }
    
    private class ToolkitFunctionParamMap(Type arrayType) : ToolkitFunctionParamBaseWithGenerics
    {
        private Type MapType { get; } = arrayType;
        
        public override object CopyToCSharpParam(nint ptr)
        {
            var instance = Activator.CreateInstance(MapType)!;
            var handle = GCHandle.Alloc(instance, GCHandleType.Pinned);
            NativeMemory.Copy((void*)ptr, (void*)handle.AddrOfPinnedObject(), (nuint)sizeof(TMapDefaultLayout<byte, byte>));
            handle.Free();
            return instance;
        }

        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out)
        {
            Out = null;
            if (!CreateUnlinkedProperty(MapType.GetGenericArguments()[0], "Key", 0, out var KeyProp))
                return false;
            var offsetOfValue = KeyProp!.ElementSize;
            if (!CreateUnlinkedProperty(MapType.GetGenericArguments()[1], "Value", offsetOfValue, out var ValueProp))
                return false;
            return _classesStatic!.AddMapParameter(function, Name, ParamType, KeyProp!, ValueProp!, out Out);
        }

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
            => throw new NotSupportedException(); // TODO: Support nested maps

        public override void TypeToFuncParam(nint ptr, object obj)
        {
            var handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
            NativeMemory.Copy((void*)handle.AddrOfPinnedObject(), (void*)ptr, (nuint)sizeof(TMapDefaultLayout<byte, byte>));
            handle.Free();
        }

        public override void FreeParam(object obj)
        {
            var handle = GCHandle.Alloc(obj, GCHandleType.Pinned);
            var disposer = (TMapDisposeHelper*)handle.AddrOfPinnedObject();
            disposer->Dispose(_memoryStatic!);
            handle.Free();
        }
    }
    
    private class ToolkitFunctionParamEnum(Type enumType) : ToolkitFunctionParamByValueType(enumType)
    {
        
        protected override int SizeOf
        {
            get
            {
                // Must be the same SizeOf as what we pass into type reflection
                if (_sizeOf == -1) _sizeOf = Marshal.SizeOf(Enum.GetUnderlyingType(ValueType));
                return _sizeOf;
            }
        }
        
        public override bool CreateParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
            out IFProperty? Out)
            => _classesStatic!.AddEnumParameter(function, Name, ParamType, ValueType, out Out);

        public override bool CreateUnlinkedProperty(string Name, int Offset, out IFProperty? Out)
        {
            var result = _classesStatic!.AddEnumProperty(Name, ValueType.Name, Offset, out var cOut);
            Out = cOut;
            return result;
        }
    }
    
    private bool TryAddParameterToFunction(IUFunction Func, string Name, Type Type, ToolkitFunctionParamBase Param, 
        PropertyFuncParam Flags) => Param.CreateParameter(Func, Name, Flags, out _);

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
        if (func != null && !func.NamePrivate.ToString().StartsWith("ExecuteUbergraph")) return true;
        // Get funcptr from blueprint code
        if (frame.Code == nint.Zero) return false;
        var pFunc = *(nint*)(frame.Code - 8);
        func = pFunc != nint.Zero ? _factoryStatic!.CreateUFunction(pFunc) : null;
        return func != null;
    }
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    internal static void execCSharpFunction(nint pOwnerObject, nint pFrame, nint returnValue)
    {
        var OwnerObject = _factoryStatic!.CreateUObject(pOwnerObject);
        var Frame = _factoryStatic!.CreateFFrame(pFrame);
        if (!TryGetUFunction(Frame, out var ufunction))
        {
            Log.Error($"{nameof(execCSharpFunction)} || Could not find the UFunction! The game will likely crash or freeze.");
            return;
        }
        var funcName = ufunction!.NamePrivate.ToString();
        var callback = _classesStatic!.GetToolkitBlueprintFunction(OwnerObject.ClassPrivate, funcName);
        if (callback == null)
            throw new Exception($"{nameof(execCSharpFunction)} || Could not find the C# function for \"{funcName}\"");
        if (Frame.Code != nint.Zero && Frame.Object == null)
            throw new Exception($"{nameof(execCSharpFunction)} || Frame->Object is nullptr");
        
        var scratch = Marshal.AllocHGlobal(ufunction.ParamSize);
        NativeMemory.Clear((void*)scratch, (nuint)ufunction.ParamSize);
        var bIsStatic = ufunction.IsStatic();
        var invokeParamLen = ufunction.HasReturnValue() ? ufunction.ParamCount - 1 : ufunction.ParamCount;
        var invokeParams = new object[bIsStatic ? invokeParamLen : invokeParamLen + 1];
        if (!GetDelegateParameters(callback, bIsStatic, out var funcParams))
            throw new Exception($"{nameof(execCSharpFunction)} || Non-static methods must have at least one parameter for owning UObject");
        if (!GetToolkitParamsFromDelegateParams(funcParams, out var managedParams))
            throw new Exception($"{nameof(execCSharpFunction)} || \"{funcName}\" || Could not construct managed parameter instances for all delegate parameters!");
        ToolkitFunctionParamBase? managedReturn = null;
        if (callback.Method.ReturnType != typeof(void) && !TryGetToolkitParam(callback.Method.ReturnType, out managedReturn))
            throw new Exception($"{nameof(execCSharpFunction)} || \"{funcName}\" || Could not construct managed parameter instance for return type!");
        var funcAttribs = funcParams.Select(x =>
            x.GetCustomAttribute<UParamAttribute>()?.FunctionParam ?? FunctionParam.None).ToList();
        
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
            else FFrame_Step(pFrame, Frame.Object!.Ptr, ptr);
            
            if (prop.PropertyFlags.HasFlag(EPropertyFlags.CPF_OutParm))
                outParmAddr[index] = Frame.MostRecentPropertyAddress;
            invokeParams[bIsStatic ? index : index + 1] = managedParams[index].CopyToCSharpParam(ptr);
        }
        if (Frame.Code != nint.Zero) Frame.Code++;
        if (!bIsStatic)
        {
            var thisArg = callback.Method.GetParameters()[0];
            if (thisArg.ParameterType.IsPointer || thisArg.ParameterType == typeof(nint))
                invokeParams[0] = pOwnerObject;
            else if (thisArg.ParameterType == typeof(IUObject))
                invokeParams[0] = _factoryStatic!.CreateUObject(pOwnerObject);
        }
        var result = callback.DynamicInvoke(invokeParams);
        
        // Copy by-reference parameters
        for (var i = 0; i < invokeParamLen; i++)
        {
            var currParam = invokeParams[bIsStatic ? i : i + 1];
            if (outParmOffset[i] != -1) managedParams[i].TypeToFuncParam(outParmAddr[i], currParam);
            else
            {
                if (!funcAttribs[i].HasFlag(FunctionParam.SuppressDispose))
                    managedParams[i].FreeParam(currParam);   
            }
        }
        
        // Return value
        if (returnProp == null)
        {
            Marshal.FreeHGlobal(scratch);
            return;
        }
        managedReturn!.TypeToFuncParam(returnValue, result!);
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
        var attrib = Delegate.Method.GetCustomAttribute<UFunctionAttribute>();
        var flags = attrib?.PropertyFunction ?? PropertyFunction.None;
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

        if (!GetToolkitParamsFromDelegateParams(delegateParams, out var managedParams))
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Could not construct managed parameter instances for all delegate parameters!");
            return false;
        }
        ToolkitFunctionParamBase? managedReturn = null;
        var bHasReturn = Delegate.Method.ReturnType != typeof(void);
        if (bHasReturn && !TryGetToolkitParam(Delegate.Method.ReturnType, out managedReturn))
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || Could not construct managed parameter instance for return type!");
            return false;
        }
        
        foreach (var (delParam, manageParam) in delegateParams.Zip(managedParams))
        {
            var delParamFlags = delParam.ParameterType.IsByRef ? PropertyFuncParam.RefParam : PropertyFuncParam.None;
            var delParamType = delParam.ParameterType.IsByRef ? delParam.ParameterType.GetElementType() : delParam.ParameterType;
            if (!TryAddParameterToFunction(newFunc, delParam.Name, delParamType, manageParam, delParamFlags))
            {
                Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || {nameof(TryAddParameterToFunction)} failed on parameter \"{delParam.Name}\"");
                return false;
            }
        }

        if (bHasReturn && !TryAddParameterToFunction(
                newFunc, "ReturnValue", Delegate.Method.ReturnType, managedReturn, PropertyFuncParam.Return))
        {
            Log.Error($"{nameof(AddBlueprintMethod)} || \"{Name}\" || {nameof(TryAddParameterToFunction)} failed on return param");
            return false;
        }
        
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
        RegisterBlueprintMethods.AddPendingFunction(newFunc);
        return true;
    }
    
    internal delegate void FFrame_StepExplicitProperty(nint frame, nint result, nint property);
    internal SHFunction<FFrame_StepExplicitProperty> _FFrame_StepExplicitProperty;
    
    private static nint GNatives;

    public void CallRegisterBlueprintMethods() => RegisterBlueprintMethods.Register();

    private static Dictionary<Type, ToolkitFunctionParamBase> FixedTypeToToolkitParamKey;

    private static bool GetToolkitParamsFromDelegateParams(ParameterInfo[] paramInfos, out List<ToolkitFunctionParamBase> paramClasses)
    {
        paramClasses = [];
        foreach (var paramInfo in paramInfos)
        {
            var paramType = paramInfo.ParameterType.IsByRef ? paramInfo.ParameterType.GetElementType() : paramInfo.ParameterType;
            if (!TryGetToolkitParam(paramType, out var funcParam))
            {
                Log.Error($"\t{nameof(TryGetToolkitParam)} failed on the parameter \"{paramInfo.Name}\"");
                return false;   
            }
            paramClasses.Add(funcParam!);
        }
        return true;
    }

    private static bool TryGetToolkitParam(Type type, out ToolkitFunctionParamBase? param)
    {
        if (FixedTypeToToolkitParamKey.TryGetValue(type, out param)) return true;
        var firstCh = type.Name.Length >= 1 ? type.Name[0] : '\0';
        // Check struct type
        if (firstCh == 'F' && type is { IsClass: false, IsInterface: false })
        {
            param = new ToolkitFunctionParamStruct(type);
            return true;
        }
        // Check object type
        // Use base type when checking that uobject type is unmanaged, IsClass is true is for pointer types
        var baseType = type.GetElementType() ?? type;
        if ((firstCh is 'U' or 'A' && type is { IsPointer: true, IsInterface: false } && !baseType.IsClass) 
            || type == typeof(IUObject))
        {
            param = new ToolkitFunctionParamObject(type);
            return true;
        }
        // Check enum type
        if (firstCh == 'E' && type.IsEnum)
        {
            param = new ToolkitFunctionParamEnum(type);
            return true;
        }
        if (type == typeof(IUClass))
        {
            param = new ToolkitFunctionParamClass();
            return true;
        }
        // Check array type
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(TArray<>))
        {
            param = new ToolkitFunctionParamArray(type);
            return true;
        }
        // Check map type
        if (type.IsGenericType && (
                type.GetGenericTypeDefinition() == typeof(TMap<,>) || 
                type.GetGenericTypeDefinition() == typeof(TMapDefaultLayout<,>)))
        {
            param = new ToolkitFunctionParamMap(type);
            return true;
        }
        return false;
    }

    internal UObjectFunctionFactory(UnrealClasses classes, IUnrealFactory factory, IUnrealMemory memory,
        IUnrealObjects objects, BasePropertyFactory propertyFactory, IRegisterBlueprintMethods registerBlueprintMethods)
    {
        Project.Scans.AddScan("GNatives", x => GNatives = x);
        Factory = factory;
        _factoryStatic = Factory;
        Classes = classes;
        _classesStatic = Classes;
        Memory = memory;
        Objects = objects;
        _memoryStatic = Memory;
        
        PropertyFactory = propertyFactory;
        RegisterBlueprintMethods = registerBlueprintMethods;
        
        _FFrame_StepExplicitProperty = new();

        FixedTypeToToolkitParamKey = new()
        {
            { typeof(sbyte), new ToolkitFunctionParamSByte() },
            { typeof(short), new ToolkitFunctionParamShort() },
            { typeof(int), new ToolkitFunctionParamInt() },
            { typeof(long), new ToolkitFunctionParamLong() },
            { typeof(byte), new ToolkitFunctionParamByte() },
            { typeof(ushort), new ToolkitFunctionParamUShort() },
            { typeof(uint), new ToolkitFunctionParamUInt() },
            { typeof(ulong), new ToolkitFunctionParamULong() },
            { typeof(float), new ToolkitFunctionParamFloat() },
            { typeof(double), new ToolkitFunctionParamDouble() },
            { typeof(bool), new ToolkitFunctionParamCBool() },
            { typeof(FName), new ToolkitFunctionParamName() },
            { typeof(FString), new ToolkitFunctionParamString() },
            { GameConfig.Instance.GetFText(), new ToolkitFunctionParamText() },
        };
    }
}

public interface IRegisterBlueprintMethods
{
    void Register();
    void AddPendingFunction(IUFunction newFunc);
    void AddPackage(IUPackage NewPackage);

    protected static ulong GenerateImportHashFromObjectPath(string ObjectPath)
    {
        var objectChars = ObjectPath.ToLower().SelectMany(
            x => new[] { x != '.' && x != ':' ? (byte)x : (byte)'/', (byte)0 }).ToArray();
        var hash = (ulong)HashAlgorithms.CityHash64.ComputeHash(objectChars).AsInt64();
        hash &= ~(3ul << 62);
        // Log.Information($"{ObjectPath} = 0x{hash:x}");
        return hash;
    }

    protected static FPackageObjectIndex CreateScriptImport(IUObject Object)
        => new(EPackageObjectType.ScriptImport, GenerateImportHashFromObjectPath(Object.GetPathName()));
}

public class RegisterBlueprintMethodsIoStoreUE4 : IRegisterBlueprintMethods
{
    
    private nint GlobalImportStore;
    
    private delegate void FGlobalImportStore_FindAllScriptObjects(nint self);
    
    private SHFunction<FGlobalImportStore_FindAllScriptObjects> _FGlobalImportStore_FindAllScriptObjects;

    private void FGlobalImportStore_FindAllScriptObjectsImpl(nint self)
    {
        if (GlobalImportStore == nint.Zero)
            GlobalImportStore = self;
        _FGlobalImportStore_FindAllScriptObjects.Hook.OriginalFunction(self);
    }
    
    public unsafe void Register()
    {
        if (GlobalImportStore != nint.Zero)
            _FGlobalImportStore_FindAllScriptObjects.Wrapper(GlobalImportStore);
    }
    
    public void AddPendingFunction(IUFunction _) {}
    
    public void AddPackage(IUPackage _) {}

    public RegisterBlueprintMethodsIoStoreUE4()
    {
        _FGlobalImportStore_FindAllScriptObjects = new(FGlobalImportStore_FindAllScriptObjectsImpl);
    }
}

public abstract class RegisterBlueprintMethodsIoStoreUE5Base : IRegisterBlueprintMethods
{
    protected IUnrealMemory Memory { get; }
    protected IUnrealFactory Factory { get; }

    protected Queue<IUObject> ScriptObjects = [];

    protected uint PackagesOffset;
    protected uint ScriptObjectsOffset;
    
    protected nint GlobalImportStore;
    
    public unsafe void Register()
    {
        // if constructor hasn't been called, then we can't call Register
        if (GlobalImportStore == nint.Zero) return;
        var pScriptMap = (TMap<FPackageObjectIndex, nint>*)(GlobalImportStore + ScriptObjectsOffset);
        var scriptMap = new TMapDictionary<FPackageObjectIndex, nint>(pScriptMap, Memory);
        while (ScriptObjects.TryDequeue(out var newObj))
        {
            var index = IRegisterBlueprintMethods.CreateScriptImport(newObj);
            scriptMap.AddValue(index, newObj.Ptr);
        }
    }

    public void AddPendingFunction(IUFunction NewFunc) => ScriptObjects.Enqueue(NewFunc);
    public void AddPackage(IUPackage NewPackage) => ScriptObjects.Enqueue(NewPackage);

    protected RegisterBlueprintMethodsIoStoreUE5Base(IUnrealMemory memory, IUnrealFactory factory)
    {
        Memory = memory;
        Factory = factory;
        Project.Settings.UsingSetting<uint>(Constants.UnrealIniId, "Packages", "FGlobalImportStore",
            value => PackagesOffset = value);
        Project.Settings.UsingSetting<uint>(Constants.UnrealIniId, "ScriptObjects", "FGlobalImportStore",
            value => ScriptObjectsOffset = value);
    }
}

public class RegisterBlueprintMethodsIoStoreUE5 : RegisterBlueprintMethodsIoStoreUE5Base
{
    private delegate nint FGlobalImportStore_FGlobalImportStore(nint self);

    private SHFunction<FGlobalImportStore_FGlobalImportStore> _FGlobalImportStore_FGlobalImportStore;

    private nint FGlobalImportStore_FGlobalImportStoreImpl(nint self)
    {
        if (GlobalImportStore == nint.Zero)
            GlobalImportStore = self;
        return _FGlobalImportStore_FGlobalImportStore.Hook.OriginalFunction(self);
    }

    public void AddPendingFunction(IUFunction NewFunc) => ScriptObjects.Enqueue(NewFunc);
    public void AddPackage(IUPackage NewPackage) => ScriptObjects.Enqueue(NewPackage);

    public RegisterBlueprintMethodsIoStoreUE5(IUnrealMemory memory, IUnrealFactory factory)
        : base (memory, factory)
        => _FGlobalImportStore_FGlobalImportStore = new(FGlobalImportStore_FGlobalImportStoreImpl);
}

public class RegisterBlueprintMethodsIoStoreUE5_6 : RegisterBlueprintMethodsIoStoreUE5Base
{
    private delegate nint FGlobalImportStore_FGlobalImportStore(nint self, nint loadingThread);

    private SHFunction<FGlobalImportStore_FGlobalImportStore> _FGlobalImportStore_FGlobalImportStore;

    private nint FGlobalImportStore_FGlobalImportStoreImpl(nint self, nint loadingThread)
    {
        if (GlobalImportStore == nint.Zero)
            GlobalImportStore = self;
        return _FGlobalImportStore_FGlobalImportStore.Hook.OriginalFunction(self, loadingThread);
    }

    public void AddPendingFunction(IUFunction NewFunc) => ScriptObjects.Enqueue(NewFunc);
    public void AddPackage(IUPackage NewPackage) => ScriptObjects.Enqueue(NewPackage);

    public RegisterBlueprintMethodsIoStoreUE5_6(IUnrealMemory memory, IUnrealFactory factory)
        : base (memory, factory)
        => _FGlobalImportStore_FGlobalImportStore = new(FGlobalImportStore_FGlobalImportStoreImpl);
}

/*
public class RegisterBlueprintMethodsLegacy : IRegisterBlueprintMethods
{
    
}
*/