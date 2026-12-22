using System.Collections;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories.UE5_4_4;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UStruct = UE.Toolkit.Core.Types.Unreal.UE5_6_1.UStruct;
using UScriptStruct = UE.Toolkit.Core.Types.Unreal.UE5_6_1.UScriptStruct;
using UEngine = UE.Toolkit.Core.Types.Unreal.UE5_6_1.UEngine;
using UPackage = UE.Toolkit.Core.Types.Unreal.UE5_5_4.UPackage;

namespace UE.Toolkit.Core.Types.Unreal.Factories.UE5_6_1;

public class UnrealFactory : BaseUnrealFactory
{
    public override nint SizeOf<T>()
    {
        var TypeName = typeof(T).Name;
        unsafe
        {
            return TypeName switch
            {
                nameof(IUObject) => sizeof(UObjectBase),
                nameof(IUClass) => sizeof(UClass),
                nameof(IUScriptStruct) => sizeof(UScriptStruct),
                nameof(IUEnum) => sizeof(UEnum),
                nameof(IUUserDefinedEnum) => sizeof(UUserDefinedEnum),
                nameof(IFProperty) => sizeof(FProperty),
                nameof(IFByteProperty) => sizeof(FByteProperty),
                nameof(IFBoolProperty) => sizeof(FBoolProperty),
                nameof(IFEnumProperty) => sizeof(FEnumProperty),
                nameof(IFObjectProperty) => sizeof(FObjectProperty),
                nameof(IFSoftClassProperty) => sizeof(FSoftClassProperty),
                nameof(IFClassProperty) => sizeof(FClassProperty),
                nameof(IFStructProperty) => sizeof(FStructProperty),
                nameof(IFMapProperty) => sizeof(FMapProperty),
                nameof(IFInterfaceProperty) => sizeof(FInterfaceProperty),
                nameof(IFArrayProperty) => sizeof(FArrayProperty),
                nameof(IFSetProperty) => sizeof(FSetProperty),
                nameof(IFOptionalProperty) => sizeof(FOptionalProperty),
                nameof(IFDelegateProperty) => sizeof(FDelegateProperty),
                _ => throw new NotSupportedException(TypeName)
            };
        }
    }
    
    public override IFProperty CreateFProperty(nint ptr) => new FProperty_UE5_4_4(ptr, this);
    public override IFByteProperty CreateFByteProperty(nint ptr) => new FByteProperty_UE5_4_4(ptr, this);
    public override IFBoolProperty CreateFBoolProperty(nint ptr) => new FBoolProperty_UE5_4_4(ptr, this);
    public override IFEnumProperty CreateFEnumProperty(nint ptr) => new FEnumProperty_UE5_4_4(ptr, this);
    public override IFObjectProperty CreateFObjectProperty(nint ptr) => new FObjectProperty_UE5_4_4(ptr, this);
    public override IFSoftClassProperty CreateFSoftClassProperty(nint ptr) => new FSoftClassProperty_UE5_4_4(ptr, this);
    public override IFClassProperty CreateFClassProperty(nint ptr) => new FClassProperty_UE5_4_4(ptr, this);
    public override IFStructProperty CreateFStructProperty(nint ptr) => new FStructProperty_UE5_4_4(ptr, this);
    public override IFMapProperty CreateFMapProperty(nint ptr) => new FMapProperty_UE5_4_4(ptr, this);
    public override IFInterfaceProperty CreateFInterfaceProperty(nint ptr) => new FInterfaceProperty_UE5_4_4(ptr, this);
    public override IFArrayProperty CreateFArrayProperty(nint ptr) => new FArrayProperty_UE5_4_4(ptr, this);
    public override IFSetProperty CreateFSetProperty(nint ptr) => new FSetProperty_UE5_4_4(ptr, this);
    public override IFOptionalProperty CreateFOptionalProperty(nint ptr) => new FOptionalProperty_UE5_4_4(ptr, this);
    public override IFDelegateProperty CreateFDelegateProperty(nint ptr) => new FDelegateProperty_UE5_4_4(ptr, this);
    public override IUObjectArray CreateUObjectArray(nint ptr) => new UObjectArray_UE5_4_4(ptr, this);
    public override IUObject CreateUObject(nint ptr) => new UObject_UE5_4_4(ptr, this, Memory);
    public override IUClass CreateUClass(nint ptr) => new UClass_UE5_6_1(ptr, this, Memory);
    public override IUScriptStruct CreateUScriptStruct(nint ptr) => new UScriptStruct_UE5_6_1(ptr, this, Memory);
    public override IUEnum CreateUEnum(nint ptr) => new UEnum_UE5_4_4(ptr, this, Memory);
    public override IUField CreateUField(nint ptr) => new UField_UE5_4_4(ptr, this, Memory);
    public override IUStruct CreateUStruct(nint ptr) => new UStruct_UE5_6_1(ptr, this, Memory);
    public override IUUserDefinedEnum CreateUUserDefinedEnum(nint ptr) => new UUserDefinedEnum_UE5_4_4(ptr, this, Memory);
    public override IUFunction CreateUFunction(nint ptr) => new UFunction_UE5_6_1(ptr, this, Memory);
    public override IUPackage CreateUPackage(nint ptr) => new UPackage_UE5_6_1(ptr, this, Memory);
    public override IICppStructOps CreateICppStructOps(IntPtr ptr) => new ICppStructOps_UE5_4_4(ptr, Memory);
    public override IFFieldClass CreateFFieldClass(nint ptr) => new FFieldClass_UE5_4_4(ptr, this);
    public override IFField CreateFField(nint ptr) => new FField_UE5_4_4(ptr, this);
    public override IFFieldVariant CreateFFieldVariant(nint ptr) => new FFieldVariantUE5_4_4(ptr, this);
    public override IFStructParams CreateFStructParams(nint ptr) => new FStructParams_UE5_4_4(ptr, this);
    public override IFClassParams CreateFClassParams(nint ptr) => new FClassParams_UE5_4_4(ptr, this);
    public override IFPropertyParams CreateFPropertyParams(nint ptr) => new FPropertyParams_UE5_4_4(ptr, this);
    public override IFGenericPropertyParams CreateFGenericPropertyParams(nint ptr) => new FGenericPropertyParams_UE5_4_4(ptr, this);
    public override IFWorldContext CreateFWorldContext(nint ptr) => new FWorldContext_UE5_4_4(ptr, this);
    public override IUEngine CreateUEngine(nint ptr) => new UEngine_UE5_6_1(ptr, this, Memory);
    public override IUGameInstance CreateUGameInstance(nint ptr) => new UGameInstance_UE5_4_4(ptr, this, Memory);
    public override IFStaticConstructObjectParameters CreateFStaticConstructObjectParameters()
        => new FStaticConstructObjectParameters_UE5_4_4(this);
    public override IFActorSpawnParameters CreateFActorSpawnParameters()
        => new FActorSpawnParameters_UE5_4_4(this);
    public override IFObjectInitializer CreateFObjectInitializer(nint ptr) => new UE4_27_2.FObjectInitializerUE4_27_2(ptr, this);
    public override IFFrame CreateFFrame(nint ptr) => new FFrame_UE5_4_4(ptr, this);
    public override IFURL CreateFURL(nint ptr) => new FURL_UE5_4_4(ptr, this, Memory);
}

public unsafe class UStruct_UE5_6_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UField_UE5_4_4(ptr, factory, memory), IUStruct
{
    private readonly UStruct* _self = (UStruct*)ptr;

    public IUStruct? SuperStruct
        => _self->SuperStruct != null ? _factory.CreateUStruct((nint)_self->SuperStruct) : null;
    public IEnumerable<IUField> Children
        => new IUFieldEnumerable(_self->Children != null ? _factory.CreateUField((nint)_self->Children) : null);
    public IEnumerable<IFField> ChildProperties =>
        new IFFieldEnumerable(_self->ChildProperties != null ? _factory.CreateFField((nint)_self->ChildProperties) : null);
    public int PropertiesSize
    {
        get => _self->PropertiesSize;
        set => _self->PropertiesSize = value;
    }
    
    public int MinAlignment
    {
        get => _self->MinAlignment;
        set => _self->MinAlignment = (short)value;
    }
    public TArray<byte> Script => _self->Script;

    public Ptr<TArray<byte>> pScript => new(&_self->Script);

    public IEnumerable<IFProperty> PropertyLink
        => new IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->PropertyLink), PropertyType.PropertyLink,
            _factory);
    
    public IEnumerable<IFProperty> RefLink
        => new IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->RefLink), PropertyType.NextRef,
            _factory);
    public IEnumerable<IFProperty> DestructorLink
        => new IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->DestructorLink), PropertyType.DestructorLink,
            _factory);
    public IEnumerable<IFProperty> PostConstructLink
        => new IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->PostConstructLink), PropertyType.PostConstructLink,
            _factory);
}

public unsafe class UScriptStruct_UE5_6_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UStruct_UE5_6_1(ptr, factory, memory), IUScriptStruct
{
    private readonly UScriptStruct* _self = (UScriptStruct*)ptr;
    public EStructFlags StructFlags => _self->StructFlags;
    public bool bPrepareCppStructOpsCompleted => _self->bPrepareCppStructOpsCompleted;
    public nint CppStructOps => _self->CppStructOps;
}

public unsafe class UClass_UE5_6_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UStruct_UE5_6_1(ptr, factory, memory), IUClass
{
    private readonly UClass* _self = (UClass*)ptr;

    public IUClass? GetSuperClass()
        => _self->GetSuperClass() != null ? _factory.CreateUClass((nint)_self->GetSuperClass()) : null;
    
    public IUFunction? GetFunction(string Name)
    {
        var FuncMapDict = new TMapDictionary<FName, Ptr<UFunction>>(
            (TMap<FName, Ptr<UFunction>>*)(&_self->FuncMap), factory.Memory
        );
        return FuncMapDict.TryGetValue(new(Name), out var Function)
            ? factory.CreateUFunction((nint)Function.Value->Value)
            : null;
    }
    
    public IEnumerable<IUFunction> GetFunctions()
    {
        var FuncMapDict = new TMapDictionary<FName, Ptr<UFunction>>(
            (TMap<FName, Ptr<UFunction>>*)(&_self->FuncMap),
            _factory.Memory
        );
        return FuncMapDict.Values.Select(x => _factory.CreateUFunction((nint)x.Value->Value));
    }
    
    public IUObject? ClassDefaultObject 
        => _self->ClassDefaultObject != null ? factory.CreateUObject((nint)_self->ClassDefaultObject ) : null;

    public nint Constructor => _self->ClassConstructor;
    public EClassFlags ClassFlags => _self->ClassFlags;
    public EClassCastFlags ClassCastFlags => _self->ClassCastFlags;
    
    public nint FuncMap => (nint)(&_self->FuncMap);
}

public unsafe class UFunction_UE5_6_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UStruct_UE5_6_1(ptr, factory, memory), IUFunction
{
    private readonly UFunction* _self = (UFunction*)ptr;

    public EFunctionFlags FunctionFlags
    {
        get => _self->FunctionFlags;
        set => _self->FunctionFlags = value;
    }
    
    public int ParamCount
    {
        get => _self->NumParms;
        set => _self->NumParms = (byte)value;
    }

    public int ParamSize
    {
        get => _self->ParmsSize;
        set => _self->ParmsSize = (ushort)value;
    }

    public int ReturnValueOffset
    {
        get => _self->ReturnValueOffset;
        set => _self->ReturnValueOffset = (ushort)value;
    }
    
    public int GetTotalParameterSize()
    {
        var LastProperty = ChildProperties.Any() ? _factory.CreateFProperty(ChildProperties.Last().Ptr) : null;
        return LastProperty != null ? LastProperty.Offset_Internal + LastProperty.ElementSize : 0;
    }

    public nint FunctionPtr
    {
        get => (nint)_self->Func;
        set => _self->Func = (void*)value;
    }
}

public unsafe class UPackage_UE5_6_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UObject_UE5_4_4(ptr, factory, memory), IUPackage
{
    private readonly UPackage* _self = (UPackage*)ptr;
    
    public FGuid Guid => new();
    
    public FName FileName => new();
    
    public EPackageFlags PackageFlags
    {
        get => _self->PackageFlagsPrivate;
        set => _self->PackageFlagsPrivate = value;
    }
    
    public ulong PackageId => _self->PackageId;

    public ulong FileSize => _self->AdditionalInfo->FileSize;
}

public unsafe class FWorldContextEnumerator(UEngine_UE5_6_1 owner, IUnrealFactory factory) 
    : IEnumerator<IFWorldContext>, IEnumerable<IFWorldContext>
{
    private int CurrentIndex = -1;
    
    #region impl IEnumerator 
    
    public bool MoveNext() => ++CurrentIndex < owner.GetWorldListInner()->ArrayNum;

    public void Reset() => CurrentIndex = -1;
    
    object? IEnumerator.Current => Current;

    public IFWorldContext Current => factory.CreateFWorldContext((nint)owner.GetWorldListInner()->AllocatorInstance[CurrentIndex].Value);


    public void Dispose() {}
    
    #endregion
    
    #region impl IEnumerable
    
    public IEnumerator<IFWorldContext> GetEnumerator() => this;
    
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    #endregion
}

public unsafe class UEngine_UE5_6_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory) 
    : UObject_UE5_4_4(ptr, factory, memory), IUEngine
{
    private readonly UEngine* _self = (UEngine*)ptr;

    internal TArray<Ptr<FWorldContext>>* GetWorldListInner()
        => factory.WorldListOffset >= 0 
            ? (TArray<Ptr<FWorldContext>>*)((nint)_self + factory.WorldListOffset) 
            : &_self->WorldList;
    
    public IEnumerable<IFWorldContext> GetWorldList() => new FWorldContextEnumerator(this, factory);
}