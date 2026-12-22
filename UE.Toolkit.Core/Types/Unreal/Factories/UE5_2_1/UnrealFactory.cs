using System.Collections;
using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories.UE5_4_4;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

using FProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FProperty;
using FByteProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FByteProperty;
using FBoolProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FBoolProperty;
using FEnumProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FEnumProperty;
using FObjectProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FObjectProperty;
using FClassProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FClassProperty;
using FStructProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FStructProperty;

using FMapProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FMapProperty;
// using FInterfaceProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FInterfaceProperty;
using FArrayProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FArrayProperty;
using FSetProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FSetProperty;
// using FOptionalProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FOptionalProperty;
using FDelegateProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FDelegateProperty;

using FPropertyParamsBase = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FPropertyParamsBase;
using FStructParams = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FStructParams;

using FField = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FField;
using FFrame = UE.Toolkit.Core.Types.Unreal.UE5_2_1.FFrame;
using UEngine = UE.Toolkit.Core.Types.Unreal.UE5_2_1.UEngine;
using UPackage = UE.Toolkit.Core.Types.Unreal.UE5_0_3.UPackage;

namespace UE.Toolkit.Core.Types.Unreal.Factories.UE5_2_1;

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
    
    public override IFProperty CreateFProperty(nint ptr) => new UE4_27_2.FPropertyUE4_27_2(ptr, this);
    public override IFByteProperty CreateFByteProperty(nint ptr) => new UE4_27_2.FBytePropertyUE4_27_2(ptr, this);
    public override IFBoolProperty CreateFBoolProperty(nint ptr) => new UE4_27_2.FBoolPropertyUE4_27_2(ptr, this);
    public override IFEnumProperty CreateFEnumProperty(nint ptr) => new UE4_27_2.FEnumPropertyUE4_27_2(ptr, this);
    public override IFObjectProperty CreateFObjectProperty(nint ptr) => new UE4_27_2.FObjectPropertyUE4_27_2(ptr, this);
    public override IFSoftClassProperty CreateFSoftClassProperty(nint ptr) => new UE4_27_2.FSoftClassPropertyUE4_27_2(ptr, this);
    public override IFClassProperty CreateFClassProperty(nint ptr) => new UE4_27_2.FClassPropertyUE4_27_2(ptr, this);
    public override IFStructProperty CreateFStructProperty(nint ptr) => new UE4_27_2.FStructPropertyUE4_27_2(ptr, this);
    public override IFMapProperty CreateFMapProperty(nint ptr) => new UE4_27_2.FMapPropertyUE4_27_2(ptr, this);
    public override IFInterfaceProperty CreateFInterfaceProperty(nint ptr) => new UE4_27_2.FInterfacePropertyUE4_27_2(ptr, this);
    public override IFArrayProperty CreateFArrayProperty(nint ptr) => new UE4_27_2.FArrayPropertyUE4_27_2(ptr, this);
    public override IFSetProperty CreateFSetProperty(nint ptr) => new UE4_27_2.FSetPropertyUE4_27_2(ptr, this);
    // public override IFOptionalProperty CreateFOptionalProperty(nint ptr) => new UE4_27_2.FOptionalPropertyUE4_27_2(ptr, this);
    public override IFOptionalProperty CreateFOptionalProperty(nint ptr) => throw new NotSupportedException();
    public override IFDelegateProperty CreateFDelegateProperty(nint ptr) => new UE4_27_2.FDelegatePropertyUE4_27_2(ptr, this);
    public override IUObjectArray CreateUObjectArray(nint ptr) => new UObjectArray_UE5_4_4(ptr, this);
    public override IUObject CreateUObject(nint ptr) => new UObject_UE5_4_4(ptr, this, Memory);
    public override IUClass CreateUClass(nint ptr) => new UClass_UE5_2_1(ptr, this, Memory);
    public override IUScriptStruct CreateUScriptStruct(nint ptr) => new UScriptStruct_UE5_2_1(ptr, this, Memory);
    public override IUEnum CreateUEnum(nint ptr) => new UEnum_UE5_4_4(ptr, this, Memory);
    public override IUField CreateUField(nint ptr) => new UField_UE5_4_4(ptr, this, Memory);
    public override IUStruct CreateUStruct(nint ptr) => new UStruct_UE5_2_1(ptr, this, Memory);
    public override IUUserDefinedEnum CreateUUserDefinedEnum(nint ptr) => new UUserDefinedEnum_UE5_4_4(ptr, this, Memory);
    public override IUFunction CreateUFunction(nint ptr) => new UFunction_UE5_2_1(ptr, this, Memory);
    public override IUPackage CreateUPackage(nint ptr) => new UPackage_UE5_2_1(ptr, this, Memory);
    public override IICppStructOps CreateICppStructOps(IntPtr ptr) => new ICppStructOps_UE5_4_4(ptr, Memory);
    public override IFFieldClass CreateFFieldClass(nint ptr) => new FFieldClass_UE5_4_4(ptr, this);
    public override IFField CreateFField(nint ptr) => new FField_UE5_2_1(ptr, this);
    public override IFFieldVariant CreateFFieldVariant(nint ptr) => new UE4_27_2.FFieldVariantUE4_27_2(ptr, this);
    public override IFStructParams CreateFStructParams(nint ptr) => new FStructParams_UE5_2_1(ptr, this);
    public override IFClassParams CreateFClassParams(nint ptr) => new UE4_27_2.FClassParamsUE4_27_2(ptr, this);
    public override IFPropertyParams CreateFPropertyParams(nint ptr) => new FPropertyParams_UE5_2_1(ptr, this);
    public override IFGenericPropertyParams CreateFGenericPropertyParams(nint ptr) => new FGenericPropertyParams_UE5_2_1(ptr, this);
    public override IFWorldContext CreateFWorldContext(nint ptr) => new FWorldContext_UE5_4_4(ptr, this);
    public override IUEngine CreateUEngine(nint ptr) => new UEngine_UE5_2_1(ptr, this, Memory);
    public override IUGameInstance CreateUGameInstance(nint ptr) => new UGameInstance_UE5_4_4(ptr, this, Memory);
    public override IFStaticConstructObjectParameters CreateFStaticConstructObjectParameters()
        => new FStaticConstructObjectParameters_UE5_4_4(this);
    public override IFActorSpawnParameters CreateFActorSpawnParameters()
        => new FActorSpawnParameters_UE5_4_4(this);
    public override IFObjectInitializer CreateFObjectInitializer(nint ptr) => new UE4_27_2.FObjectInitializerUE4_27_2(ptr, this);
    public override IFFrame CreateFFrame(nint ptr) => new FFrame_UE5_2_1(ptr, this);
    public override IFURL CreateFURL(nint ptr) => new FURL_UE5_4_4(ptr, this, Memory);
}

public unsafe class UScriptStruct_UE5_2_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UStruct_UE5_2_1(ptr, factory, memory), IUScriptStruct
{
    private readonly UScriptStruct* _self = (UScriptStruct*)ptr;
    public EStructFlags StructFlags => _self->StructFlags;
    public bool bPrepareCppStructOpsCompleted => _self->bPrepareCppStructOpsCompleted;
    public nint CppStructOps => _self->CppStructOps;
}

public unsafe class UStruct_UE5_2_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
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
        set => _self->MinAlignment = value;
    }
    public TArray<byte> Script => _self->Script;

    public Ptr<TArray<byte>> pScript => new(&_self->Script);

    public IEnumerable<IFProperty> PropertyLink
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->PropertyLink), PropertyType.PropertyLink,
            _factory);
    
    public IEnumerable<IFProperty> RefLink
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->RefLink), PropertyType.NextRef,
            _factory);
    public IEnumerable<IFProperty> DestructorLink
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->DestructorLink), PropertyType.DestructorLink,
            _factory);
    public IEnumerable<IFProperty> PostConstructLink
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->PostConstructLink), PropertyType.PostConstructLink,
            _factory);
}

public unsafe class UClass_UE5_2_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UStruct_UE5_2_1(ptr, factory, memory), IUClass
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

public unsafe class FStructParams_UE5_2_1(nint ptr, IUnrealFactory factory) : IFStructParams
{
    private readonly FStructParams* _self = (FStructParams*)ptr;
    protected readonly IUnrealFactory _factory = factory;

    public nint Ptr => (nint)_self;

    public nint OuterFunc => _self->OuterFunc;
    public nint SuperFunc => _self->SuperFunc;
    public nint StructOpsFunc => _self->StructOpsFunc;
    public string Name => Marshal.PtrToStringUTF8(_self->NameUTF8)!;
    public ulong Size => _self->SizeOf;
    public ulong Alignment => _self->AlignOf;
    public EObjectFlags ObjectFlags => _self->ObjectFlags;
    public EStructFlags StructFlags => _self->StructFlags;
    public int PropertyCount => _self->NumProperties;
    public IFPropertyParams? GetProperty(int Index)
    {
        var Result = ((FStructParams*)Ptr)->GetProperty(Index);
        return Result != null ? _factory.CreateFPropertyParams((nint)Result) : null;
    }
    
    public IEnumerable<IFPropertyParams> Properties => new FPropertyParamEnumerator(this);
}

public unsafe class FPropertyParams_UE5_2_1(nint ptr, IUnrealFactory factory) : IFPropertyParams
{
    private readonly FPropertyParamsBase* _self = (FPropertyParamsBase*)ptr;
    protected readonly IUnrealFactory _factory = factory;   
    
    public nint Ptr => (nint)_self;
    public string Name => Marshal.PtrToStringUTF8(_self->NameUTF8)!;
    public EPropertyFlags PropertyFlags => _self->PropertyFlags;
    public EPropertyGenFlags GenFlags => _self->PropertyGenFlags;
    public EObjectFlags ObjectFlags => _self->ObjectFlags;
}

public unsafe class FGenericPropertyParams_UE5_2_1(nint ptr, IUnrealFactory factory) 
    : FPropertyParams_UE5_2_1(ptr, factory), IFGenericPropertyParams
{
    private readonly FGenericPropertyParams* _self = (FGenericPropertyParams*)ptr;

    public int ArrayDim => _self->Super.ArrayDim;
    public int Offset => _self->Super.Offset;
}

public unsafe class FField_UE5_2_1(nint ptr, IUnrealFactory factory)
    : IFField
{
    private readonly FField* _self = (FField*)ptr;
    protected readonly IUnrealFactory _factory = factory;

    public nint Ptr => ptr;
    public nint VTable => _self->_vtable;
    public IFFieldClass ClassPrivate => _factory.CreateFFieldClass((nint)_self->class_private);
    public IFFieldVariant Owner => factory.CreateFFieldVariant((nint)(&_self->owner));
    public IFField? Next => _self->next != null ? _factory.CreateFField((nint)_self->next) : null;
    public string NamePrivate => _self->name_private.ToString();
    public EObjectFlags FlagsPrivate => _self->flags_private;

    public void SetOwnerUObject(IUObject owner)
    {
        _self->owner.Object = (Unreal.UE4_27_2.UObjectBase*)owner.Ptr;
        _self->owner.bIsUObject = true;
    }

    public void SetOwnerFField(IFField owner)
    {
        _self->owner.Field = (FField*)owner.Ptr;
        _self->owner.bIsUObject = false;
    }
}

/*
public unsafe class FProperty_UE5_2_1(nint ptr, IUnrealFactory factory)
    : FField_UE5_2_1(ptr, factory), IFProperty
{
    private readonly FProperty* _self = (FProperty*)ptr;

    public int ArrayDim => _self->array_dim;
    public int ElementSize => _self->element_size;
    public EPropertyFlags PropertyFlags => _self->property_flags;
    public ushort RepIndex => _self->rep_index;
    public byte BlueprintReplicationCondition => _self->blueprint_rep_cond;
    public int Offset_Internal => _self->offset_internal;
    public IEnumerable<IFProperty> PropertyLinkNext
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->prop_link_next), PropertyType.PropertyLink,
            _factory);
    public IEnumerable<IFProperty> NextRef
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->next_ref), PropertyType.NextRef,
            _factory);
    public IEnumerable<IFProperty> DestructorLinkNext
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->dtor_link_next), PropertyType.DestructorLink,
            _factory);
    public IEnumerable<IFProperty> PostConstructLinkNext
        => new UE4_27_2.IFPropertyEnumerable(_factory.CreateFProperty((nint)_self->post_ct_link_next), PropertyType.PostConstructLink,
            _factory);
    public string RepNotifyFunc => _self->rep_notify_func.ToString();
}
*/

public unsafe class FWorldContextEnumerator(UEngine_UE5_2_1 owner, IUnrealFactory factory) 
    : IEnumerator<IFWorldContext>, IEnumerable<IFWorldContext>
{
    private int CurrentIndex = -1;
    
    #region impl IEnumerator 
    
    public bool MoveNext() => ++CurrentIndex < owner.GetWorldListInner()->ArrayNum;

    public void Reset() => CurrentIndex = -1;

    public IFWorldContext Current => factory.CreateFWorldContext((nint)owner.GetWorldListInner()->AllocatorInstance[CurrentIndex].Value);

    object? IEnumerator.Current => Current;

    public void Dispose() {}
    
    #endregion
    
    #region impl IEnumerable
    
    public IEnumerator<IFWorldContext> GetEnumerator() => this;
    
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    
    #endregion
}

public unsafe class UEngine_UE5_2_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory) 
    : UObject_UE5_4_4(ptr, factory, memory), IUEngine
{
    private readonly UEngine* _self = (UEngine*)ptr;

    internal TArray<Ptr<FWorldContext>>* GetWorldListInner()
        => factory.WorldListOffset >= 0 
            ? (TArray<Ptr<FWorldContext>>*)((nint)_self + factory.WorldListOffset) 
            : &_self->WorldList;
    
    public IEnumerable<IFWorldContext> GetWorldList() => new FWorldContextEnumerator(this, factory);
}

public unsafe class FFrame_UE5_2_1(nint ptr, IUnrealFactory factory)
    : IFFrame
{
    private readonly FFrame* _self = (FFrame*)ptr;
    protected readonly IUnrealFactory _factory = factory;
    public nint Ptr => (nint)_self;

    public IUFunction? Node => _self->Node != null ? _factory.CreateUFunction((nint)_self->Node) : null;
    public IUObject? Object => _self->Object != null ? _factory.CreateUObject((nint)_self->Object) : null;
    
    public nint Code
    {
        get => _self->Code;
        set => _self->Code = value;
    }

    public IFProperty? MostRecentProperty => _self->MostRecentProperty != null ? _factory.CreateFProperty((nint)_self->MostRecentProperty) : null;
    public IntPtr MostRecentPropertyAddress
    {
        get => _self->MostRecentPropertyAddress;
        set => _self->MostRecentPropertyAddress = value;
    }
    public IFFrame? PreviousFrame => _self->PreviousFrame != null ? _factory.CreateFFrame((nint)_self->PreviousFrame) : null;
    public IntPtr OutParms => _self->OutParms;

    public IFField? PropertyChainForCompiledIn
    {
        get => _self->PropertyChainForCompiledIn != null ? _factory.CreateFField((nint)_self->PropertyChainForCompiledIn) : null;
        set => _self->PropertyChainForCompiledIn = value != null ? (FField*)value?.Ptr : null;
    }
    
    public IUFunction? CurrentNativeFunction => _self->CurrentNativeFunction != null ? _factory.CreateUFunction((nint)_self->CurrentNativeFunction) : null;
}

public unsafe class UFunction_UE5_2_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UStruct_UE5_2_1(ptr, factory, memory), IUFunction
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

public unsafe class UPackage_UE5_2_1(nint ptr, IUnrealFactory factory, IUnrealMemoryInternal memory)
    : UObject_UE5_4_4(ptr, factory, memory), IUPackage
{
    private readonly UPackage* _self = (UPackage*)ptr;
    
    public EPackageFlags PackageFlags
    {
        get => _self->PackageFlagsPrivate;
        set => _self->PackageFlagsPrivate = value;
    }

    public FGuid Guid => _self->Guid;

    public ulong PackageId => _self->PackageId;

    public FName FileName => _self->FileName;

    public ulong FileSize => _self->FileSize;
}