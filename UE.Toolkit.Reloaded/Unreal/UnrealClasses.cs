using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Reloaded.Hooks.Definitions;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Common;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Common;
using UE.Toolkit.Reloaded.Common.GameConfigs;
using UE.Toolkit.Reloaded.Reflection;
// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Reloaded.Unreal;

public unsafe class UnrealClasses : IUnrealClasses
{
    // Used in Engine version 4.27
    internal delegate void GetPrivateStaticClassBody_UE4(nint packageName, nint name, UClass** returnClass,
        nint registerNativeFunc, uint size, uint align, uint flags, ulong castFlags, nint config, nint inClassCtor,
        nint vtableHelperCtorCaller, nint addRefObjects, nint superFn, nint withinFn, byte isDynamic, nint dynamicFn);

    private SHFunction<GetPrivateStaticClassBody_UE4> _GetPrivateStaticClassBodyUE4;

    private void GetPrivateStaticClassBodyUE4(
        nint packageName,
        nint name,
        UClass** returnClass,
        nint registerNativeFunc,
        uint size,
        uint align,
        uint flags,
        ulong castFlags,
        nint config,
        nint inClassCtor,
        nint vtableHelperCtorCaller, // xor eax,eax, ret
        nint addRefObjects, // ret
        nint superFn, // [superType]::StaticClass
        nint withinFn, // usually UObject::StaticClass
        byte isDynamic,
        nint dynamicFn)
    {
        TryExtendClass(name, inClassCtor, ref size);
        _GetPrivateStaticClassBodyUE4!.Hook!.OriginalFunction(packageName, name, returnClass, registerNativeFunc, size,
            align,
            flags, castFlags, config, inClassCtor, vtableHelperCtorCaller, addRefObjects, superFn, withinFn, isDynamic,
            dynamicFn);
        AddToClassList(name, returnClass);
        TryHookStructLink(returnClass);
    }

    // NOTE: 5.0 has it's own signature, but the parameters are identical in count and data type
    // Used in Engine versions 5.1+
    internal delegate void GetPrivateStaticClassBody_UE5(nint packageName, nint name, UClass** returnClass,
        nint registerNativeFunc, uint size, uint align, uint flags, ulong castFlags, nint config, nint inClassCtor,
        nint vtableHelperCtorCaller, nint staticFn, nint superFn, nint withinFn);

    private SHFunction<GetPrivateStaticClassBody_UE5> _GetPrivateStaticClassBodyUE5;

    private void GetPrivateStaticClassBodyUE5(
        nint packageName,
        nint name,
        UClass** returnClass,
        nint registerNativeFunc,
        uint size,
        uint align,
        uint flags,
        ulong castFlags,
        nint config,
        nint inClassCtor,
        nint vtableHelperCtorCaller, // xor eax,eax, ret
        nint staticFn,
        nint superFn, // [superType]::StaticClass
        nint withinFn) // usually UObject::StaticClass
    {
        TryExtendClass(name, inClassCtor, ref size);
        _GetPrivateStaticClassBodyUE5!.Hook!.OriginalFunction(packageName, name, returnClass, registerNativeFunc, size,
            align, flags, castFlags, config, inClassCtor, vtableHelperCtorCaller, staticFn, superFn, withinFn);
        AddToClassList(name, returnClass);
        TryHookStructLink(returnClass);
    }

    private void TryExtendClass(nint pClassName, nint classCtor, ref uint Size)
    {
        var ClassName = Marshal.PtrToStringUni(pClassName);
        if (ClassName == null || !ClassExtensions.TryGetValue(ClassName, out var Extension)) return;
        var OldSize = Size;
        Size += Extension.ExtraSize;
        if (classCtor != nint.Zero)
        {
            Extension.ConstructorHook = FollowThunkToGetAppropriateHook(classCtor, Extension.Constructor);
        }

        if (OldSize != Size)
        {
            Log.Debug($"Extended {ClassName}: new size ({OldSize} -> {Size})");
        }
    }

    private void AddToClassList(nint name, UClass** returnClass)
    {
        var ClassName = Marshal.PtrToStringUni(name);
        if (ClassName == null) return;
        Classes.GetOrAdd(ClassName, Factory.CreateUClass((nint)(*returnClass)));
        /*
        IUClass? currentClass = Factory.CreateUClass((nint)(*returnClass));
        while (currentClass != null)
        {
            Classes.GetOrAdd(ClassName, currentClass);
            currentClass = currentClass.GetSuperClass();
        }
        */
    }

    private bool bAddedClass;

    internal void AddToClassList(IUClass pClass)
    {
        Classes.GetOrAdd(pClass.NamePrivate.ToString(), pClass);
        if (bAddedClass || Classes.TryGetValue("Class", out _)) return;
        bAddedClass = true;
        AddToClassList(pClass.ClassPrivate);
    }

    private IHook<ClassExtension.ExtensionConstructor> FollowThunkToGetAppropriateHook
        (nint addr, ClassExtension.ExtensionConstructor ctorHook)
    {
        // build a new multicast delegate by injecting the native function, followed by custom code
        // this reference will live for program's lifetime so there's no need to store hook in the caller
        IHook<ClassExtension.ExtensionConstructor>? retHook = null;
        ClassExtension.ExtensionConstructor ctorHookReal = x =>
        {
            if (retHook == null)
            {
                Log.Error("retHook is null. Game will crash.");
                return;
            }

            retHook.OriginalFunction(x);
        };
        var Process = System.Diagnostics.Process.GetCurrentProcess();
        var BaseAddress = Process.MainModule!.BaseAddress;
        ctorHookReal += ctorHook;
        var offset = (int)(addr - BaseAddress);
        var transformed = Address.GetAddressMayThunk(offset);
        // Log.Debug($"Transformed address: {addr:X} -> {transformed:X}");
        retHook = Hooks.CreateHook(ctorHookReal, (long)transformed).Activate();
        return retHook;
    }

    private void TryHookStructLink(UClass** ppClass)
    {
        if (_StructLink != null) return;
        var LinkAddr = *(nint*)(*(nint*)(*ppClass) + UStructLinkOffset);
        var Process = System.Diagnostics.Process.GetCurrentProcess();
        var Offset = (int)(LinkAddr - Process.MainModule!.BaseAddress);
        _StructLink = Hooks.CreateHook<UStruct_Link>(UStruct_LinkImpl, (long)Address.GetIndirectAddressShort(Offset))
            .Activate();
    }

    private delegate void UStruct_Link(UStruct* pThis, nint Ar, byte bRelinkExistingProperties);

    private IHook<UStruct_Link>? _StructLink = null;
    private uint UStructLinkOffset;
    private Dictionary<string, FName>? ObjectWithLinkTypes;

    private void UStruct_LinkImpl(UStruct* pThis, nint Ar, byte bRelinkExistingProperties)
    {
        ObjectWithLinkTypes ??= new()
        {
            { "Class", new FName("Class", EFindName.FNAME_Find) },
            { "ScriptStruct", new FName("ScriptStruct", EFindName.FNAME_Find) },
            { "UserDefinedStruct", new FName("UserDefinedStruct", EFindName.FNAME_Find) },
            { "Function", new FName("Function", EFindName.FNAME_Find) },
        };
        _StructLink!.OriginalFunction(pThis, Ar, bRelinkExistingProperties);
        var This = Factory.CreateUStruct((nint)pThis);
        var TypeEnum = StructType.None;
        var ClassName = This.ClassPrivate.NamePrivate;
        if (ClassName.Equals(ObjectWithLinkTypes["Class"])) TypeEnum |= StructType.Class;
        else if (ClassName.Equals(ObjectWithLinkTypes["ScriptStruct"])
                 || ClassName.Equals(ObjectWithLinkTypes["UserDefinedStruct"])) TypeEnum |= StructType.ScriptStruct;
        if (TypeEnum.HasFlag(StructType.ScriptStruct)) // Add to ScriptStruct list
            ScriptStructs.TryAdd(This.NamePrivate.ToString(), Factory.CreateUScriptStruct(This.Ptr));
        if (TypeEnum != StructType.None)
        {
            var Class = Factory.CreateUClass(This.Ptr);
            foreach (var Property in Class.PropertyLink)
            {
                var FieldTypeName = ((FFieldClass*)Property.ClassPrivate.Ptr)->Name;
                FieldTypes.TryAdd(FieldTypeName.ComparisonIndex.Value,
                    new(Property.VTable, Property.ClassPrivate));
            }
        }
    }

    private delegate nint GetStaticStruct(nint pInRegister, nint pStructOuter, nint pStructName, nint Size, int Crc);

    private SHFunction<GetStaticStruct> _GetStaticStruct;
    private static Dictionary<string, IUObject> PackageNameToUObject = new();
    private static string? PackageNameToUObjectKey;
    private static Func<nint>? GetStaticStructCurrentCallback = null;

    public string? GetPackageNameToUObjectKey() => PackageNameToUObjectKey;

    public IUObject? GetEnginePackage()
    {
        var PackageName = "/Script/Engine";
        if (PackageNameToUObject.TryGetValue(PackageName, out var Object)) return Object;
        var NewPackage = Objects.FindObjectByName(PackageName, "Package");
        PackageNameToUObject[PackageName] = NewPackage;
        return NewPackage;
    }

    public IUObject? GetGamePackage()
    {
        if (PackageNameToUObject.TryGetValue(PackageNameToUObjectKey, out var Object)) return Object;
        var NewPackage = Objects.FindObjectByName(PackageNameToUObjectKey, "Package");
        PackageNameToUObject[PackageNameToUObjectKey] = NewPackage;
        return NewPackage;
    }

    private nint GetStaticStructImpl(nint pInRegister, nint pStructOuter, nint pStructName, nint Size, int Crc)
        => _GetStaticStruct!.Hook!.OriginalFunction(pInRegister, pStructOuter, pStructName, Size, Crc);
    
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static nint GetStaticStructCallback() => GetStaticStructCurrentCallback!();

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    internal static nint FStructProperty_OuterFunc_Callback() => PackageNameToUObject[PackageNameToUObjectKey!].Ptr;

    internal delegate void ConstructUScriptStruct(nint ppScriptStruct, nint pStructParams);

    private SHFunction<ConstructUScriptStruct> _ConstructUScriptStruct;

    private void ConstructUScriptStructImpl(nint ppScriptStruct, nint pStructParams)
    {
        if (Mod.Config.LogScriptStructEnabled)
        {
            var StructParams = Factory.CreateFStructParams(pStructParams);
            Log.Information(
                $"{StructParams.Name} @ 0x{StructParams.Ptr:x} || Object Flags: {StructParams.ObjectFlags} || Struct Flags: {StructParams.StructFlags} || Size: 0x{StructParams.Size:x} || Align: 0x{StructParams.Alignment:x})");
            foreach (var Property in StructParams.Properties)
                Log.Information(
                    $"\t\t {Property.Name} @ 0x{Property.Ptr:x} || Gen Flags: {Property.GenFlags} || Property Flags: {Property.PropertyFlags} || Object Flags: {Property.ObjectFlags}");
        }

        _ConstructUScriptStruct!.Hook!.OriginalFunction(ppScriptStruct, pStructParams);
    }

    private delegate Guid* UUserDefinedStruct_GetCustomGuid(nint self, Guid* __return_storage_ptr__);

    private int UUserDefinedStruct_GetCustomGuid_Offset;

    #region IUnrealClasses implementation

    public void AddExtension<TObject>(uint ExtraSize, Action<ToolkitUObject<TObject>> callback)
        where TObject : unmanaged
        => ClassExtensions.GetOrAdd(UnrealObjects.GetObjectTypeName<TObject>(), new ClassExtension(ExtraSize,
            obj => callback(new((TObject*)*(nint*)obj))));

    public bool GetClassInfoFromClass<TObject>(out IUClass? Value) where TObject : unmanaged
        => GetClassInfoFromName(typeof(TObject).Name, out Value);

    public bool GetClassInfoFromName(string Name, out IUClass? Value)
        => Classes.TryGetValue(Name.EndsWith("_Repr") ? Name[1..^5] : Name[1..], out Value);

    public bool GetScriptStructInfoFromType<TObject>(out IUScriptStruct? Value) where TObject : unmanaged
        => GetScriptStructInfoFromName(typeof(TObject).Name, out Value);

    public bool GetScriptStructInfoFromName(string Name, out IUScriptStruct? Value)
        => ScriptStructs.TryGetValue(Name[1..], out Value);

    public bool GetEnumInfoFromType<TObject>(out IUEnum? Value) where TObject : unmanaged
        => GetEnumInfoFromName(typeof(TObject).Name, out Value);

    private delegate nint GetStaticEnum(nint pInRegister, nint pEnumOuter, nint pEnumName, nint Size, int Crc);

    private SHFunction<GetStaticEnum> _GetStaticEnum;

    private nint GetStaticEnumImpl(nint pInRegister, nint pEnumOuter, nint pEnumName, nint Size, int Crc)
    {
        var pEnum = _GetStaticEnum!.Hook!.OriginalFunction(pInRegister, pEnumOuter, pEnumName, Size, Crc);
        var Enum = Factory.CreateUEnum(pEnum);
        Enums.TryAdd(Enum.NamePrivate.ToString(), Enum);
        return pEnum;
    }

    public bool GetEnumInfoFromName(string Name, out IUEnum? Value) => Enums.TryGetValue(Name, out Value);

    // START ADD PROPERTIES

    public bool AddI8Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI8(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddI16Property(string Class, string Name, int Offset, out IFProperty? Property) 
        => PropertyFactory.CreateI16(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddI32Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI32(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddI64Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI64(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddU8Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU8(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddU16Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU16(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddU32Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU32(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddU64Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU64(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddF32Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateF32(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddF64Property(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateF64(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddCBoolProperty(string Class, string Name, int Offset, out IFBoolProperty? Property)
        => PropertyFactory.CreateCBool(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddBitBoolProperty(string Class, string Name, int Offset, int Bit, out IFBoolProperty? Property) 
        => PropertyFactory.CreateBitBool(out Property, Class, Name, Offset, Bit, PropertyVisibility.Public);

    public bool AddStructProperty<TField>(string Class, string Name, int Offset, out IFStructProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateStruct<TField>(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddObjectProperty<TField>(string Class, string Name, int Offset, out IFObjectProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateObject<TField>(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddClassProperty<TField>(string Class, string Name, int Offset, out IFClassProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateClass<TField>(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddNameProperty(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateName(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddStringProperty(string Class, string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateString(out Property, Class, Name, Offset, PropertyVisibility.Public);

    public bool AddTextProperty(string Class, string Text, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateText(out Property, Class, Text, Offset, PropertyVisibility.Public);

    public bool AddArrayProperty(string Class, string Name, int Offset, IFProperty Inner, out IFArrayProperty? Property) 
        => PropertyFactory.CreateArray(out Property, Class, Name, Offset, PropertyVisibility.Public, Inner);

    public bool AddMapProperty(string Class, string Name, int Offset,
        IFProperty Key, IFProperty Value, out IFMapProperty? Property) 
        => PropertyFactory.CreateMap(out Property, Class, Name, Offset, PropertyVisibility.Public, Key, Value);

    public bool AddEnumProperty<TField>(string Class, string Name, int Offset, out IFEnumProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateEnum<TField>(out Property, Class, Name, Offset, PropertyVisibility.Public);

    // Struct Field Extension Methods (no parent)

    public bool AddI8Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI8(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddI16Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI16(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddI32Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI32(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddI64Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateI64(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddU8Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU8(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddU16Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU16(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddU32Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU32(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddU64Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateU64(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddF32Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateF32(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddF64Property(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateF64(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddCBoolProperty(string Name, int Offset, out IFBoolProperty? Property)
        => PropertyFactory.CreateCBool(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddBitBoolProperty(string Name, int Offset, int Bit, out IFBoolProperty? Property)
        => PropertyFactory.CreateBitBool(out Property, Name, Offset, Bit, PropertyVisibility.Public);

    public bool AddStructProperty<TField>(string Name, int Offset, out IFStructProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateStruct<TField>(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddStructProperty(string Name, string TypeName, int Offset, out IFStructProperty? Property)
        => PropertyFactory.CreateStruct(out Property, Name, TypeName, Offset, PropertyVisibility.Public);

    public bool AddStructProperty_DataTableSpecial(string Name, string TypeName, int Offset,
        out IFObjectProperty? Property)
        => PropertyFactory.CreateStructDTSpecial(out Property, Name, TypeName, Offset, PropertyVisibility.Public);

    public bool AddObjectProperty<TField>(string Name, int Offset, out IFObjectProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateObject<TField>(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddObjectProperty(string Name, string TypeName, int Offset, out IFObjectProperty? Property)
        => PropertyFactory.CreateObject(out Property, Name, TypeName, Offset, PropertyVisibility.Public);

    public bool AddNameProperty(string Name, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateName(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddStringProperty(string String, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateString(out Property, String, Offset, PropertyVisibility.Public);

    public bool AddTextProperty(string Text, int Offset, out IFProperty? Property)
        => PropertyFactory.CreateText(out Property, Text, Offset, PropertyVisibility.Public);

    public bool AddArrayProperty(string Name, int Offset, IFProperty Inner, out IFArrayProperty? Property)
        => PropertyFactory.CreateArray(out Property, Name, Offset, PropertyVisibility.Public, Inner);

    public bool AddMapProperty(string Name, int Offset, IFProperty Key, IFProperty Value, out IFMapProperty? Property)
        => PropertyFactory.CreateMap(out Property, Name, Offset, PropertyVisibility.Public, Key, Value);

    public bool AddEnumProperty<TField>(string Name, int Offset, out IFEnumProperty? Property)
        where TField : unmanaged
        => PropertyFactory.CreateEnum<TField>(out Property, Name, Offset, PropertyVisibility.Public);

    public bool AddEnumProperty(string Name, string TypeName, int Offset, out IFEnumProperty? Property)
        => PropertyFactory.CreateEnum(out Property, Name, TypeName, Offset, PropertyVisibility.Public);

    #endregion
    
    #region Add Function Parameter Methods

    public bool AddI8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddI8Parameter(function, Name, ParamType, out Out);
    
    public bool AddI16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddI16Parameter(function, Name, ParamType, out Out);
    
    public bool AddI32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddI32Parameter(function, Name, ParamType, out Out);
    
    public bool AddI64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddI64Parameter(function, Name, ParamType, out Out);
    
    public bool AddU8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddU8Parameter(function, Name, ParamType, out Out);
    
    public bool AddU16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddU16Parameter(function, Name, ParamType, out Out);
    
    public bool AddU32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddU32Parameter(function, Name, ParamType, out Out);
    
    public bool AddU64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddU64Parameter(function, Name, ParamType, out Out);
    
    public bool AddF32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddF32Parameter(function, Name, ParamType, out Out);
    
    public bool AddF64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddF64Parameter(function, Name, ParamType, out Out);

    public bool AddCBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddCBoolParameter(function, Name, ParamType, out Out);
    
    public bool AddBitBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddBitBoolParameter(function, Name, ParamType, out Out);

    public bool AddStructParameter(IUFunction function, string Name, PropertyFuncParam ParamType, 
        Type CSharpType, out IFProperty? Out)
        => PropertyFactory.AddStructParameter(function, Name, ParamType, CSharpType, out Out);
    
    public bool AddObjectParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type? CSharpType, out IFProperty? Out)
        => PropertyFactory.AddObjectParameter(function, Name, ParamType, CSharpType, out Out);
    
    public bool AddClassParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddClassParameter(function, Name, ParamType, out Out);
    
    public bool AddNameParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddNameParameter(function, Name, ParamType, out Out);
    
    public bool AddStringParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddStringParameter(function, Name, ParamType, out Out);
    
    public bool AddTextParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => PropertyFactory.AddTextParameter(function, Name, ParamType, out Out);
    
    public bool AddArrayParameter(IUFunction function, string Name, PropertyFuncParam ParamType, IFProperty Inner, out IFProperty? Out)
        => PropertyFactory.AddArrayParameter(function, Name, ParamType, Inner, out Out);
    
    public bool AddMapParameter(IUFunction function, string Name, PropertyFuncParam ParamType, IFProperty Key, IFProperty Value, out IFProperty? Out)
        => PropertyFactory.AddMapParameter(function, Name, ParamType, Key, Value, out Out);

    public bool AddEnumParameter(IUFunction function, string Name, PropertyFuncParam ParamType, Type CSharpType,
        out IFProperty? Out)
        => PropertyFactory.AddEnumParameter(function, Name, ParamType, CSharpType, out Out);
    
    #endregion

    #region IUnrealClasses Add Property Controls

    public void SkipInitializationForNextProperty() => FlagsBuilder.SkipInitializationForNextProperty();

    #endregion

    #region IUnrealClasses Create Property Params

    public IFGenericPropertyParams? CreateI8Param(string Name, int Offset)
        => TypeFactory.CreateI8Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateI16Param(string Name, int Offset)
        => TypeFactory.CreateI16Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateI32Param(string Name, int Offset)
        => TypeFactory.CreateI32Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateI64Param(string Name, int Offset)
        => TypeFactory.CreateI64Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateU8Param(string Name, int Offset)
        => TypeFactory.CreateU8Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateU16Param(string Name, int Offset)
        => TypeFactory.CreateU16Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateU32Param(string Name, int Offset)
        => TypeFactory.CreateU32Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateU64Param(string Name, int Offset)
        => TypeFactory.CreateU64Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateF32Param(string Name, int Offset)
        => TypeFactory.CreateF32Param(Name, Offset, out var Out) ? Out : null;

    public IFGenericPropertyParams? CreateF64Param(string Name, int Offset)
        => TypeFactory.CreateF64Param(Name, Offset, out var Out) ? Out : null;

    #endregion

    #region IUnrealClasses Create Object Types
    
    internal void AddScriptStruct(IUScriptStruct ustruct)
        => ScriptStructs.TryAdd(ustruct.NamePrivate.ToString(), ustruct);

    public bool CreateScriptStruct(string Name, int Size, List<IFPropertyParams> Fields, out IUScriptStruct? Out)
        => UObjectTypeFactory.CreateScriptStruct(Name, Size, Fields, out Out);

    public bool CreateScriptStruct(string Name, int Size, Action<IUScriptStruct> PostConstruct, out IUScriptStruct? Out)
        => UObjectTypeFactory.CreateScriptStruct(Name, Size, PostConstruct, out Out);

    public bool CreateScriptStruct<TStruct>(string Name, out IUScriptStruct? Out) where TStruct : unmanaged
        => UObjectTypeFactory.CreateScriptStruct<TStruct>(Name, out Out);

    private void SetPrivateStaticClassBodyForTypeFactory()
    {
        if (UObjectTypeFactory.IsUE5()) UObjectTypeFactory._getPrivateStaticClassBody_UE5 ??= GetPrivateStaticClassBodyUE5;
        else UObjectTypeFactory._getPrivateStaticClassBody_UE4 ??= GetPrivateStaticClassBodyUE4;
    }

    private string GetPackageName(string? Package)
        => Package ?? GetPackageNameToUObjectKey() ?? "/Script/CoreUObject";

    public bool CreateClass(
        string? Package, string Name, int extraSize, Action<nint> ObjectConstructor, Action<IUClass> ClassConstructor,
        IUClass SuperClass, IUClass WithinClass, out IUClass? Out)
    {
        SetPrivateStaticClassBodyForTypeFactory();
        return UObjectTypeFactory.CreateClass(GetPackageName(Package), Name, extraSize,
            ObjectConstructor, ClassConstructor, SuperClass, WithinClass, out Out);
    }

    public bool CreateClass<TObject>(string? Package, string Name, Action<nint>? ObjectConstructor,
        Action<IUClass>? ClassConstructor, IUClass SuperClass, IUClass WithinClass, out IUClass? Out)
        where TObject : unmanaged
    {
        SetPrivateStaticClassBodyForTypeFactory();
        return UObjectTypeFactory.CreateClass<TObject>(GetPackageName(Package),Name, ObjectConstructor, 
            ClassConstructor, SuperClass, WithinClass, out Out);       
    }

    public bool CreateClass<TObject>(string? Package, string Name, Action<nint>? ObjectConstructor, IUClass SuperClass,
        IUClass WithinClass, out IUClass? Out) where TObject : unmanaged
    {
        SetPrivateStaticClassBodyForTypeFactory();
        return UObjectTypeFactory.CreateClass<TObject>(GetPackageName(Package),Name, ObjectConstructor, 
            SuperClass, WithinClass, out Out);
    }

    public bool AddBlueprintMethod(string Class, string Name, Delegate Delegate)
        => UObjectFunctionFactory.AddBlueprintMethod(Class, Name, Delegate);

    public bool CreatePackage(string Name, out IUPackage? Package) =>
        UObjectTypeFactory.CreatePackage(Name, out Package);

    public void RegisterBlueprintMethods() => UObjectFunctionFactory.CallRegisterBlueprintMethods();
    
#endregion
    
    #region IUnrealClassesInternal implementation

    public bool GetFieldClassGlobal(FName Name, out FieldClassGlobal FieldClass)
        => FieldTypes.TryGetValue(Name.ComparisonIndex.Value, out FieldClass);
    
    internal readonly Dictionary<string, Dictionary<string, Delegate>> ToolkitBPFunctions = [];
    
    public Delegate? GetToolkitBlueprintFunction(IUClass Class, string Name)
        => ToolkitBPFunctions.TryGetValue(Class.NamePrivate.ToString(), out var delegates) ? delegates.GetValueOrDefault(Name) : null;    
    #endregion
    
    #region ITypeReflection implementation

    public Type GetFText() => GameConfig.Instance.GetFText();
    public int GetFTextSize() => GameConfig.Instance.GetFTextSize();
    public ISoftObjectPath IntoSoftObjectPath(nint ptr) => GameConfig.Instance.IntoSoftObjectPath(ptr);
    
    public string GetPropertyTypeName(IFProperty prop)
    {
        var className = prop.ClassPrivate.Name;
        switch (className)
        {
            case "BoolProperty":
                return "bool";
            case "ByteProperty":
                var byteProp = Factory.Cast<IFByteProperty>(prop);
                return byteProp.Enum?.NamePrivate.ToString() ?? "byte";
            case "Int8Property":
                return "byte";
            case "Int16Property":
                return "short";
            case "UInt16Property":
                return "ushort";
            case "IntProperty":
                return "int";
            case "UInt32Property":
                return "uint";
            case "Int64Property":
                return "long";
            case "UInt64Property":
                return "ulong";
            case "FloatProperty":
                return "float";
            case "DoubleProperty":
                return "double";
            case "NameProperty":
                return "FName";
            case "StrProperty":
                return "FString";
            case "TextProperty":
                return "FText";
            case "DataTableRowHandle":
                return "FDataTableRowHandle";
            case "ObjectProperty":
                return $"{Factory.Cast<IFObjectProperty>(prop).PropertyClass.NamePrivate}*";
            case "SoftObjectProperty":
                return $"TSoftObjectPtr<{Factory.Cast<IFObjectProperty>(prop).PropertyClass.NamePrivate}>";
            case "SoftClassProperty":
                return $"TSoftClassPtr<{Factory.Cast<IFSoftClassProperty>(prop).MetaClass.NamePrivate}>";
            case "StructProperty":
                return Factory.Cast<IFStructProperty>(prop).Struct.NamePrivate.ToString();
            case "ClassProperty":
            case "ClassPtrProperty":
                return Factory.Cast<IFClassProperty>(prop).MetaClass!.NamePrivate.ToString();
            case "EnumProperty":
                return Factory.Cast<IFEnumProperty>(prop).Enum.NamePrivate.ToString();
            case "MapProperty":
                var mapProp = Factory.Cast<IFMapProperty>(prop);
                var mapPropKeyType = GetPropertyTypeName(mapProp.KeyProp);
                var mapPropValueType = GetPropertyTypeName(mapProp.ValueProp);
                return $"TMap<{mapPropKeyType}, {mapPropValueType}>";
            case "InterfaceProperty":
                return $"TScriptInterface<{Factory.Cast<IFInterfaceProperty>(prop).NamePrivate}>";
            case "ArrayProperty":
                return $"TArray<{GetPropertyTypeName(Factory.Cast<IFArrayProperty>(prop).Inner)}>";
            case "SetProperty":
                return $"TSet<{GetPropertyTypeName(Factory.Cast<IFSetProperty>(prop).ElementProp)}>";
            case "DelegateProperty":
                return "FScriptDelegate";
            case "MulticastInlineDelegateProperty":
            case "MulticastSparseDelegateProperty":
                return "FMulticastScriptDelegate";
            case "WeakObjectProperty":
                return "FWeakObjectPtr";
            case "FieldPathProperty":
                return "FFieldPath";
            case "Utf8StrProperty":
                return "FUtf8String";
            case "AnsiStrProperty":
                return "FAnsiString";
            default:
                Log.Warning($"Unknown Property: {className}");
                return className;
        }
    }

    public int GetOffsetFor_UScriptStruct_GetCustomGuid() => UUserDefinedStruct_GetCustomGuid_Offset;

    #endregion

    private ConcurrentDictionary<string, ClassExtension> ClassExtensions = new();
    private ConcurrentDictionary<string, IUClass> Classes = new();
    private ConcurrentDictionary<string, IUScriptStruct> ScriptStructs = new();
    private ConcurrentDictionary<string, IUEnum> Enums = new();
    private ConcurrentDictionary<ulong, FieldClassGlobal> FieldTypes = new();
    private ConcurrentDictionary<string, nint> DataTableRowToVTable = new();
    
    private IUnrealFactory Factory;
    private IUnrealMemory Memory;
    private IUnrealObjects Objects;
    private IReloadedHooks Hooks;
    private ResolveAddress Address;
    internal IUnrealSpawning? Spawning;

    private BasePropertyFactory PropertyFactory;
    private BaseTypeFactory TypeFactory;
    private IPropertyFlagsBuilder FlagsBuilder;
    private BaseUObjectTypeFactory UObjectTypeFactory;
    private UObjectFunctionFactory UObjectFunctionFactory;
    private IRegisterBlueprintMethods RegisterBlueprintMethodsInstance;

    internal void SetSpawningSingleton(IUnrealSpawning spawning)
    {
        Spawning = spawning;
        UObjectFunctionFactory.Spawning = spawning;
        UObjectTypeFactory.Spawning = spawning;
    }

    public UnrealClasses(IUnrealFactory _Factory, IUnrealMemory _Memory, IUnrealObjects _Objects, IReloadedHooks _Hooks, ResolveAddress _Address)
    {
        Factory = _Factory;
        Memory = _Memory;
        Objects = _Objects;
        Hooks = _Hooks;
        Address = _Address;

        FlagsBuilder = GameConfig.Instance.FlagsBuilder;
        PropertyFactory = GameConfig.Instance.PropertyFactory(this);
        TypeFactory = GameConfig.Instance.TypeFactory(this);
        RegisterBlueprintMethodsInstance = GameConfig.Instance.CreateRegisterBlueprintMethods();
        UObjectTypeFactory = GameConfig.Instance.UObjectTypeFactory(this, Objects, TypeFactory);
        UObjectTypeFactory._ConstructUScriptStruct = ConstructUScriptStructImpl;
        UObjectTypeFactory._AddScriptStruct = AddScriptStruct;
        UObjectTypeFactory.RegisterBlueprintMethods = RegisterBlueprintMethodsInstance;
        UObjectFunctionFactory = new(this, Factory, Memory, Objects, PropertyFactory,
            RegisterBlueprintMethodsInstance);
        
        Project.Settings.UsingSetting<uint>(Constants.UnrealIniId, "Link", nameof(UStruct),
            value => UStructLinkOffset = value);
        
        Project.Settings.UsingSetting<string>(Constants.UnrealIniId, "GamePackage", nameof(UPackage),
            value => PackageNameToUObjectKey = value);
        
        Project.Settings.UsingSetting<int>(Constants.UnrealIniId, "GetCustomGuid", nameof(UScriptStruct),
            value => UUserDefinedStruct_GetCustomGuid_Offset = value);
        
        _GetPrivateStaticClassBodyUE4 = new(GetPrivateStaticClassBodyUE4);
        _GetPrivateStaticClassBodyUE5 = new(GetPrivateStaticClassBodyUE5);
        _GetStaticStruct = new(GetStaticStructImpl);
        _GetStaticEnum = new(GetStaticEnumImpl);
        _ConstructUScriptStruct = new(ConstructUScriptStructImpl);

        // Store the vtable for each DataTable's row type. Since structs don't have default objects like classes, we
        // have to obtain it from the first entry of each DataTable, so at least once instance of a row's type must
        // exist for it to be usable in Object XML. Without the vtable, the game will crash when trying to
        // deallocate the DataTable.
        // However, if the row type is a UserDefinedStruct, then it won't have a vtable.
        Objects.OnObjectLoaded += Object =>
        {
            var DataTableObject = Factory.CreateUObject((nint)Object.Self);
            if (!Object.Name.StartsWith("DT_") || DataTableObject.ClassPrivate.NamePrivate.ToString() != "DataTable") return;
            var DataTable = new UDataTableManaged<Core.Types.Ptr<nint>>((UDataTable<Core.Types.Ptr<nint>>*)Object.Self, Memory);
            var RowType = Factory.CreateUScriptStruct((nint)DataTable.Self->RowStruct);
            var RowName = RowType.NamePrivate.ToString();
            var GetCustomGuid = Hooks.CreateWrapper<UUserDefinedStruct_GetCustomGuid>(
                *(nint*)(RowType.VTable + UUserDefinedStruct_GetCustomGuid_Offset), out _);
            var TypeGuid = Guid.Empty;
            GetCustomGuid(RowType.Ptr, &TypeGuid);
            if (DataTable.Count == 0 || TypeGuid != Guid.Empty) return;
            if (!DataTableRowToVTable.ContainsKey(RowName))
                DataTableRowToVTable.TryAdd(RowName, *DataTable.Values.First().Value->Value);
            foreach (var Element in DataTable.Values)
                *Element.Value->Value = DataTableRowToVTable[RowName];
        };
    }
}

public class ClassExtension(uint extraSize, ClassExtension.ExtensionConstructor constructor)
{
    public uint ExtraSize { get; init; } = extraSize;

    // public unsafe delegate void ExtensionConstructor<T>(T* Self) where T: unmanaged;
    public delegate void ExtensionConstructor(nint Self);
    public ExtensionConstructor Constructor { get; init; } = constructor;
    internal IHook<ExtensionConstructor>? ConstructorHook = null;
}