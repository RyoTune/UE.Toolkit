using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Reloaded.Reflection;

public abstract class BasePropertyFactory(IUnrealFactory factory, IUnrealMemory memory, 
    IUnrealClasses classes, IPropertyFlagsBuilder flags)
{
    private Dictionary<string, FName>? PropertyNames;
    
    // Lazy load property name cache, we need to do this to ensure that FName::FName() is valid
    private static Dictionary<string, FName> InitializePropertyNames() => new()
    {
        { "ByteProperty", new FName("ByteProperty", EFindName.FNAME_Find) },
        { "IntProperty", new FName("IntProperty", EFindName.FNAME_Find) },
        { "BoolProperty", new FName("BoolProperty", EFindName.FNAME_Find) },
        { "FloatProperty", new FName("FloatProperty", EFindName.FNAME_Find) },
        { "ObjectProperty", new FName("ObjectProperty", EFindName.FNAME_Find) },
        { "NameProperty", new FName("NameProperty", EFindName.FNAME_Find) },
        { "DelegateProperty", new FName("DelegateProperty", EFindName.FNAME_Find) },
        { "DoubleProperty", new FName("DoubleProperty", EFindName.FNAME_Find) },
        { "ArrayProperty", new FName("ArrayProperty", EFindName.FNAME_Find) },
        { "StructProperty", new FName("StructProperty", EFindName.FNAME_Find) },
        { "VectorProperty", new FName("VectorProperty", EFindName.FNAME_Find) },
        { "RotatorProperty", new FName("RotatorProperty", EFindName.FNAME_Find) },
        { "StrProperty", new FName("StrProperty", EFindName.FNAME_Find) },
        { "TextProperty", new FName("TextProperty", EFindName.FNAME_Find) },
        { "InterfaceProperty", new FName("InterfaceProperty", EFindName.FNAME_Find) },
        { "MulticastDelegateProperty", new FName("MulticastDelegateProperty", EFindName.FNAME_Find) },
        { "LazyObjectProperty", new FName("LazyObjectProperty", EFindName.FNAME_Find) },
        { "SoftObjectProperty", new FName("SoftObjectProperty", EFindName.FNAME_Find) },
        { "Int64Property", new FName("Int64Property", EFindName.FNAME_Find) },
        { "Int32Property", new FName("Int32Property", EFindName.FNAME_Find) },
        { "Int16Property", new FName("Int16Property", EFindName.FNAME_Find) },
        { "Int8Property", new FName("Int8Property", EFindName.FNAME_Find) },
        { "UInt64Property", new FName("UInt64Property", EFindName.FNAME_Find) },
        { "UInt32Property", new FName("UInt32Property", EFindName.FNAME_Find) },
        { "UInt16Property", new FName("UInt16Property", EFindName.FNAME_Find) },
        { "MapProperty", new FName("MapProperty", EFindName.FNAME_Find) },
        { "SetProperty", new FName("SetProperty", EFindName.FNAME_Find) },
        { "EnumProperty", new FName("EnumProperty", EFindName.FNAME_Find) },
    };

    public bool CheckPropertyEquality(string Name, uint OtherValue)
    {
        PropertyNames ??= InitializePropertyNames();
        if (!PropertyNames.TryGetValue(Name, out var Value))
            return false;
        return Value.ComparisonIndex.Value == OtherValue;
    }

    protected bool GetProperty(string Name, out FieldClassGlobal? FieldClass)
    {
        FieldClass = null;
        PropertyNames ??= InitializePropertyNames();
        return PropertyNames.TryGetValue(Name, out var SerialName) 
               && Classes.GetFieldClassGlobal(SerialName, out FieldClass);
    }
    
    protected bool TryGetClass(string ClassName, out IUStruct? Reflection)
    {
        Reflection = null;
        var IsClass = Classes.GetClassInfoFromName(ClassName, out var ClassReflection);
        var IsStruct = Classes.GetScriptStructInfoFromName(ClassName, out var StructReflection);
        if (!IsClass && !IsStruct) return false;
        Reflection = IsClass ? ClassReflection : StructReflection;
        return true;
    }
    
    protected bool TryGetClassAndProperty(string ClassName, string PropertyName, out IUStruct? Reflection,
        out FieldClassGlobal? PropertyClass)
    {
        Reflection = null;
        PropertyClass = null;
        var IsClass = Classes.GetClassInfoFromName(ClassName, out var ClassReflection);
        var IsStruct = Classes.GetScriptStructInfoFromName(ClassName, out var StructReflection);
        GetProperty(PropertyName, out PropertyClass);
        if ((!IsClass && !IsStruct) || PropertyClass == null) return false;
        Reflection = IsClass ? ClassReflection : StructReflection;
        return true;
    }
    
    #region INTERNAL INTERFACE
    
    protected abstract void LinkToPropertyList(IFProperty Property, IUStruct? Reflect);

    internal abstract void LinkToFunctionList(IUFunction Function, IUClass Reflect);
    
    #region Properties Owned by a Class

    protected abstract void SetPropertySuperFields(IFField Field, string Name, IUStruct ClassReflection,
        FieldClassGlobal PropertyClass);
    
    protected abstract void SetCopyPropertyFields<T>(IFProperty Property, int Offset, PropertyVisibility Visibility, PropertyFuncParam FuncParam)
        where T : unmanaged;
    
    protected abstract void SetStringPropertyFields<T>(IFProperty Property, int Offset, PropertyVisibility Visibility, PropertyFuncParam FuncParam)
        where T : unmanaged;
    
    protected abstract void SetTextPropertyFields<T>(IFProperty Property, int Offset, PropertyVisibility Visibility, PropertyFuncParam FuncParam)
        where T : unmanaged;

    private bool CreatePropertyInner<TProperty>(out IFProperty? NewProperty,
        string Class, string Name, int Offset, string PropertyName, PropertyVisibility Visibility,
        Action<IFProperty, int, PropertyVisibility, PropertyFuncParam> Callback)
        where TProperty : unmanaged
    {
        NewProperty = null;
        if (!TryGetClass(Class, out var ClassReflection)) return false;
        return CreatePropertyInner<TProperty>(out NewProperty, ClassReflection!, Name, Offset,
            PropertyName, Visibility, PropertyFuncParam.NOT_A_PARAM, Callback);
    }

    private bool CreatePropertyInner<TProperty>(out IFProperty? NewProperty,
        IUStruct Struct, string Name, int Offset, string PropertyName, PropertyVisibility Visibility, 
        PropertyFuncParam ParamType, Action<IFProperty, int, PropertyVisibility, PropertyFuncParam> Callback)
    {
        NewProperty = null;
        if (!GetProperty(PropertyName, out var PropertyClass)) return false;
        var Alloc = Memory.Malloc(Marshal.SizeOf<TProperty>(), FIELD_ALIGNMENT);
        SetPropertySuperFields(Factory.CreateFField(Alloc), Name, Struct, PropertyClass);
        NewProperty = Factory.CreateFProperty(Alloc);
        Callback(NewProperty, Offset, Visibility, ParamType);
        LinkToPropertyList(NewProperty, Struct);
        return true;   
    }
    
    // Classes Start
    protected bool CreateCopyPropertyInner<TField, TProperty>(out IFProperty? NewProperty,
        string Class, string Name, int Offset, string PropertyName, PropertyVisibility Visibility)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Class, Name,
            Offset, PropertyName, Visibility, SetCopyPropertyFields<TField>);
    
    protected bool CreateStringPropertyInner<TField, TProperty>(out IFProperty? NewProperty,
        string Class, string Name, int Offset, string PropertyName, PropertyVisibility Visibility)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Class, Name,
            Offset, PropertyName, Visibility, SetStringPropertyFields<TField>);
    
    protected bool CreateTextPropertyInner<TField, TProperty>(out IFProperty? NewProperty,
        string Class, string Name, int Offset, string PropertyName, PropertyVisibility Visibility)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Class, Name,
            Offset, PropertyName, Visibility, SetTextPropertyFields<TField>);
    
    // Classes End
    // Functions Start
    
    protected bool CreateCopyPropertyInner<TField, TProperty>(out IFProperty? NewProperty, IUFunction Function, 
        string Name, int Offset, string PropertyName, PropertyFuncParam ParamType)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Function, Name,
            Offset, PropertyName, PropertyVisibility.Public, ParamType, SetCopyPropertyFields<TField>);
    
    
    protected bool CreateStringPropertyInner<TField, TProperty>(out IFProperty? NewProperty, IUFunction Function, 
        string Name, int Offset, string PropertyName, PropertyFuncParam ParamType)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Function, Name,
            Offset, PropertyName, PropertyVisibility.Public, ParamType, SetStringPropertyFields<TField>);
    
    protected bool CreateTextPropertyInner<TField, TProperty>(out IFProperty? NewProperty, IUFunction Function, 
        string Name, int Offset, string PropertyName, PropertyFuncParam ParamType)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Function, Name,
            Offset, PropertyName, PropertyVisibility.Public, ParamType, SetTextPropertyFields<TField>);    
    // Functions End
    #endregion
    
    // Used in cases where we're constructing a type parameter for a generic type such as an array or map,
    // so we don't want the element linked to a class. Set no parent initially, then let the array/map
    // property initializer set the owners for the type params.
    #region Unowned Properties
    
    protected abstract void SetPropertySuperFieldsNoOwner(IFField Field, string Name, FieldClassGlobal PropertyClass);

    private bool CreatePropertyInner<TProperty>(out IFProperty? NewProperty,
        string Name, int Offset, string PropertyName, PropertyVisibility Visibility,
        Action<IFProperty, int, PropertyVisibility, PropertyFuncParam> Callback)
        where TProperty : unmanaged
    {
        NewProperty = null;
        if (!GetProperty(PropertyName, out var PropertyClass)) return false;
        var Alloc = Memory.Malloc(Marshal.SizeOf<TProperty>(), FIELD_ALIGNMENT);
        SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass!);
        NewProperty = Factory.CreateFProperty(Alloc);
        Callback(NewProperty, Offset, Visibility, PropertyFuncParam.None);
        LinkToPropertyList(NewProperty, null);
        return true;
    }
    
    protected bool CreateCopyPropertyInner<TField, TProperty>(out IFProperty? NewProperty,
        string Name, int Offset, string PropertyName, PropertyVisibility Visibility)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Name,
            Offset, PropertyName, Visibility, SetCopyPropertyFields<TField>);
    
    protected bool CreateStringPropertyInner<TField, TProperty>(out IFProperty? NewProperty,
        string Name, int Offset, string PropertyName, PropertyVisibility Visibility)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Name,
            Offset, PropertyName, Visibility, SetStringPropertyFields<TField>);
    
    protected bool CreateTextPropertyInner<TField, TProperty>(out IFProperty? NewProperty,
        string Name, int Offset, string PropertyName, PropertyVisibility Visibility)
        where TField : unmanaged
        where TProperty : unmanaged
        => CreatePropertyInner<TProperty>(out NewProperty, Name,
            Offset, PropertyName, Visibility, SetTextPropertyFields<TField>);
    
    #endregion

    protected abstract void SetBoolPropertyFields(IFBoolProperty Property, BooleanMask Mask);
    
    protected bool CreateBoolPropertyInner(out IFBoolProperty? NewProperty, string Class, string Name, int Offset, 
        PropertyVisibility Visibility, BooleanMask Mask)
    {
        NewProperty = null;
        if (!CreateCopyPropertyInner<byte, FBoolProperty>(out var BaseProperty, Class, Name, Offset, 
                "BoolProperty", Visibility))
            return false;
        NewProperty = Factory.CreateFBoolProperty(BaseProperty!.Ptr);
        SetBoolPropertyFields(NewProperty, Mask);
        return true;
    }
    
    protected bool CreateBoolPropertyInner(out IFProperty? BaseProperty, IUFunction Function, string Name, int Offset, 
        PropertyFuncParam FuncParam, BooleanMask Mask)
    {
        if (!CreateCopyPropertyInner<byte, FBoolProperty>(out BaseProperty,
                Function, Name, Offset, "BoolProperty", FuncParam))
            return false;
        var NewProperty = Factory.CreateFBoolProperty(BaseProperty!.Ptr);
        SetBoolPropertyFields(NewProperty, Mask);
        return true;
    }
    
    protected bool CreateBoolPropertyInner(out IFBoolProperty? NewProperty, string Name, int Offset, 
        PropertyVisibility Visibility, BooleanMask Mask)
    {
        NewProperty = null;
        if (!CreateCopyPropertyInner<byte, FBoolProperty>(out var BaseProperty, Name, Offset, 
                "BoolProperty", Visibility))
            return false;
        NewProperty = Factory.CreateFBoolProperty(BaseProperty!.Ptr);
        SetBoolPropertyFields(NewProperty, Mask);
        return true;
    }

    private IFProperty GetPreviousPropertyInner(IFProperty Property, IUStruct Reflect,
        Func<IUStruct, IEnumerable<IFProperty>> FirstProperty, Func<IFProperty, IEnumerable<IFProperty>> NextProperty)
    {
        IFProperty? TargetProp = null;
        var MinimumOffset = Reflect.SuperStruct?.PropertiesSize ?? 0;
        foreach (var Prop in FirstProperty(Reflect))
        {
            // We're the last element in the chain
            var StopConditions = !NextProperty(Prop).Any() ||
                                 // The next element will have a larger offset than our new field, so insert before them
                                 NextProperty(Prop).First().Offset_Internal > Property.Offset_Internal ||
                                 // The next element is from the super class, stop since the property chain of a supertype
                                 // is shared between it and all subtypes
                                 NextProperty(Prop).First().Offset_Internal < MinimumOffset;
            if (StopConditions)
            {
                TargetProp = Prop;
                break;               
            }
        }
        return TargetProp!;       
    }
    
    protected IFProperty GetPreviousProperty(IFProperty Property, IUStruct Reflect)
        => GetPreviousPropertyInner(Property, Reflect, 
            x => x.PropertyLink, x => x.PropertyLinkNext);
    
    protected IFProperty GetPreviousRefProperty(IFProperty Property, IUStruct Reflect)
        => GetPreviousPropertyInner(Property, Reflect, 
            x => x.RefLink, x => x.NextRef);

    protected bool AnyDirectlyDefinedProperties(IUStruct Reflect)
    {
        var SuperSize = Reflect.SuperStruct?.PropertiesSize ?? 0;
        return Reflect.PropertyLink.Any() && Reflect.PropertyLink.First().Offset_Internal >= SuperSize;
    }
    
    #endregion
   
    #region PUBLIC INTERFACE

    public bool CreateI8<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner : unmanaged => CreateI8(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);

    public abstract bool CreateI8(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateI8(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateI16<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateI16(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);

    public abstract bool CreateI16(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateI16(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateI32<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateI32(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateI32(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateI32(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateI64<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateI64(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateI64(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
        
    public abstract bool CreateI64(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateU8<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateU8(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateU8(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateU8(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateU16<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateU16(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateU16(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateU16(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateU32<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateU32(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateU32(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateU32(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateU64<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateU64(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateU64(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateU64(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateF32<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateF32(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateF32(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateF32(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateF64<TOwner>(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TOwner: unmanaged => CreateF64(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateF64(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateF64(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public bool CreateCBool<TOwner>(out IFBoolProperty? NewProperty, string Name, int Offset, 
        PropertyVisibility Visibility) where TOwner : unmanaged
        => CreateCBool(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public bool CreateCBool(out IFBoolProperty? NewProperty, string Class, string Name, int Offset, 
        PropertyVisibility Visibility)
        => CreateBoolPropertyInner(out NewProperty, Class, Name, Offset, Visibility, new(1, 255));
    
    public bool CreateCBool(out IFBoolProperty? NewProperty, string Name, int Offset, 
        PropertyVisibility Visibility)
        => CreateBoolPropertyInner(out NewProperty, Name, Offset, Visibility, new(1, 255));

    public bool CreateBitBool<TOwner>(out IFBoolProperty? NewProperty, string Name, int Offset,
        int Bit, PropertyVisibility Visibility) where TOwner : unmanaged
        => CreateBitBool(out NewProperty, typeof(TOwner).Name, Name, Offset, Bit, Visibility);

    public bool CreateBitBool(out IFBoolProperty? NewProperty, string Class, string Name, int Offset, 
        int Bit, PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (Bit > 7) return false;
        var Mask = (byte)(1 << Bit);
        return CreateBoolPropertyInner(out NewProperty, Class, Name, Offset, Visibility, new(Mask, Mask));
    }
    
    public bool CreateBitBool(out IFBoolProperty? NewProperty, string Name, int Offset, 
        int Bit, PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (Bit > 7) return false;
        var Mask = (byte)(1 << Bit);
        return CreateBoolPropertyInner(out NewProperty, Name, Offset, Visibility, new(Mask, Mask));
    }

    public bool CreateStruct<TOwner, TField>(out IFStructProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TOwner : unmanaged
        where TField : unmanaged
        => CreateStruct<TField>(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);

    public abstract bool CreateStruct<TField>(out IFStructProperty? NewProperty,
        string Class, string Name, int Offset, PropertyVisibility Visibility)
        where TField : unmanaged;
    
    public abstract bool CreateStruct<TField>(out IFStructProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TField : unmanaged;

    public abstract bool CreateStruct(out IFStructProperty? NewProperty,
        string Name, string TypeName, int Offset, PropertyVisibility Visibility);
    
    public abstract bool CreateStruct(out IFStructProperty? NewProperty, IUFunction Function,
        string Name, string TypeName, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType);
    
    public abstract bool CreateStructDTSpecial(out IFObjectProperty? NewProperty,
        string Name, string TypeName, int Offset, PropertyVisibility Visibility);
    
    public bool CreateObject<TOwner, TField>(out IFObjectProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TOwner : unmanaged
        where TField : unmanaged
        => CreateObject<TField>(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateObject<TField>(out IFObjectProperty? NewProperty,
        string Class, string Name, int Offset, PropertyVisibility Visibility)
        where TField : unmanaged;
    
    public abstract bool CreateObject<TField>(out IFObjectProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TField : unmanaged;

    public abstract bool CreateObject(out IFObjectProperty? NewProperty,
        string Name, string TypeName, int Offset, PropertyVisibility Visibility);
    
    public abstract bool CreateObject(out IFObjectProperty? NewProperty, IUFunction Function,
        string Name, string TypeName, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType);
    
    public bool CreateClass<TClass, TField>(out IFClassProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TClass : unmanaged
        where TField : unmanaged
        => CreateClass<TField>(out NewProperty, typeof(TClass).Name, Name, Offset, Visibility);

    public bool CreateClass<TField>(out IFClassProperty? NewProperty,
        string Class, string Name, int Offset, PropertyVisibility Visibility)
        where TField : unmanaged
    {
        NewProperty = null;
        if (!CreateObject<TField>(out var ObjectProperty, Class, Name, Offset, Visibility))
            return false;
        NewProperty = Factory.CreateFClassProperty(ObjectProperty!.Ptr);
        return true;
    }

    public bool CreateClass(out IFObjectProperty? NewProperty, IUFunction Function,
        string Name, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType)
    {
        NewProperty = null;
        if (!CreateObject(out var ObjectProperty, Function, Name, "Class", Offset, Visibility, ParamType))
            return false;
        NewProperty = Factory.CreateFClassProperty(ObjectProperty!.Ptr);
        return true;   
    }
    
    public bool CreateName<TOwner>(out IFProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TOwner : unmanaged
        => CreateName(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateName(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateName(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) ;

    public bool CreateString<TOwner>(out IFProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TOwner : unmanaged
        => CreateString(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateString(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateString(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) ;

    public bool CreateText<TOwner>(out IFProperty? NewProperty,
        string Name, int Offset, PropertyVisibility Visibility)
        where TOwner : unmanaged
        => CreateText(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
    
    public abstract bool CreateText(out IFProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateText(out IFProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) ;
    
    public bool CreateArray<TOwner>(out IFArrayProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility, IFProperty Inner)
        where TOwner: unmanaged
        => CreateArray(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility, Inner);

    public abstract bool CreateArray(out IFArrayProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility, IFProperty Inner);

    public abstract bool CreateArray(out IFArrayProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility, IFProperty Inner);

    public abstract bool CreateArray(out IFArrayProperty? NewProperty, IUFunction Function, string Name,
        int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType, IFProperty Inner);
    
    public bool CreateMap<TOwner>(out IFMapProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility, IFProperty Key, IFProperty Value)
        where TOwner: unmanaged
        => CreateMap(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility, Key, Value);

    public abstract bool CreateMap(out IFMapProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility, IFProperty Key, IFProperty Value);
    
    public abstract bool CreateMap(out IFMapProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility, IFProperty Key, IFProperty Value);
    
    public abstract bool CreateMap(out IFMapProperty? NewProperty, IUFunction Function, string Name, int Offset,
        PropertyVisibility Visibility, PropertyFuncParam ParamType, IFProperty Key, IFProperty Value);
    
    public bool CreateEnum<TOwner, TEnum>(out IFEnumProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility)
        where TOwner: unmanaged
        where TEnum: unmanaged 
        => CreateEnum<TEnum>(out NewProperty, typeof(TOwner).Name, Name, Offset, Visibility);
     
    public abstract bool CreateEnum<TEnum>(out IFEnumProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility)
        where TEnum : unmanaged;
    
    protected delegate bool CreateEnumUnderlyingType(out IFProperty? Property, string Name, int Offset,
        PropertyVisibility Visibility);
    
    public abstract bool CreateEnum<TEnum>(out IFEnumProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility) where TEnum : unmanaged;
    
    public abstract bool CreateEnum(out IFEnumProperty? NewProperty, string Name, string TypeName, int Offset,
        PropertyVisibility Visibility);

    public abstract bool CreateEnum(out IFEnumProperty? NewProperty, IUFunction Function, string Name,
        string TypeName, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType);
    
    #endregion
    
    #region BLUEPRINT METHODS

    public abstract bool AddI8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddI16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddI32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddI64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddU8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddU16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddU32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddU64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddF32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddF64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddCBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);
    
    public abstract bool AddBitBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddNameParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddStringParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);

    public abstract bool AddTextParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);
    
    public abstract bool AddStructParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type CSharpType, out IFProperty? Out);
    
    public abstract bool AddObjectParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type? CSharpType, out IFProperty? Out);
    
    public abstract bool AddClassParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out);
    
    public abstract bool AddArrayParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        IFProperty Inner, out IFProperty? Out);
    
    public abstract bool AddMapParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        IFProperty Key, IFProperty Value, out IFProperty? Out);
    
    public abstract bool AddEnumParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type CSharpType, out IFProperty? Out);
    
    #endregion
    
    protected delegate byte FProperty_ContainsObjectReference(nint self, nint EncounteredStructProps, EPropertyObjectReferenceType InReferenceType);

    protected int FProperty_ContainsObjectReference_Offset;

    protected readonly IUnrealFactory Factory = factory;
    protected readonly IUnrealMemory Memory = memory;
    protected readonly IUnrealClasses Classes = classes;
    protected readonly IPropertyFlagsBuilder Flags = flags;

    protected const int FIELD_ALIGNMENT = 0x80;
}

[Flags]
public enum PropertyBuilderFlags
{
    None = 0,
    NoCtor = 1 << 0, // ZeroConstructor, can just be memset
    Copy = 1 << 1, // If property can be memcpy'd.
    NoDtor = 1 << 2, // No destructor
    Hash = 1 << 3, // Can be hashed
    Skip = 1 << 4, // Skip serialization
    RefParam = 1 << 5, // Function parmeter passed by reference
    Return = 1 << 6, // Return value for a function
    FuncParam = 1 << 7, // Is a function param
}

public struct BooleanMask(byte byteMask, byte fieldMask)
{
    public byte ByteMask { get; } = byteMask;
    public byte FieldMask { get; } = fieldMask;
}

public abstract class PropertyFactoryDefault(
    IUnrealFactory factory,
    IUnrealMemory memory,
    IUnrealClasses classes,
    IPropertyFlagsBuilder flags)
    : BasePropertyFactory(factory, memory, classes, flags)
{
     public override bool CreateI8(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<byte, FProperty>(out NewProperty, Class, Name, Offset, "Int8Property", Visibility);
    
    public override bool CreateI16(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<short, FProperty>(out NewProperty, Class, Name, Offset, "Int16Property", Visibility);
    
    public override bool CreateI32(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<int, FProperty>(out NewProperty, Class, Name, Offset, "IntProperty", Visibility);
    
    public override bool CreateI64(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<long, FProperty>(out NewProperty, Class, Name, Offset, "Int64Property", Visibility);
    
    public override bool CreateU8(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<byte, FProperty>(out NewProperty, Class, Name, Offset, "Int8Property", Visibility);
    
    public override bool CreateU16(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<short, FProperty>(out NewProperty, Class, Name, Offset, "UInt16Property", Visibility);
    
    public override bool CreateU32(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<int, FProperty>(out NewProperty, Class, Name, Offset, "UInt32Property", Visibility);
    
    public override bool CreateU64(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<long, FProperty>(out NewProperty, Class, Name, Offset, "UInt64Property", Visibility);
    
    public override bool CreateF32(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<float, FProperty>(out NewProperty, Class, Name, Offset, "FloatProperty", Visibility);
    
    public override bool CreateF64(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<double, FProperty>(out NewProperty, Class, Name, Offset, "DoubleProperty", Visibility);
    
    public override bool CreateI8(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<byte, FProperty>(out NewProperty, Name, Offset, "Int8Property", Visibility);
    
    public override bool CreateI16(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<short, FProperty>(out NewProperty, Name, Offset, "Int16Property", Visibility);
    
    public override bool CreateI32(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<int, FProperty>(out NewProperty, Name, Offset, "IntProperty", Visibility);
    
    public override bool CreateI64(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<long, FProperty>(out NewProperty, Name, Offset, "Int64Property", Visibility);
    
    public override bool CreateU8(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<byte, FProperty>(out NewProperty, Name, Offset, "Int8Property", Visibility);
    
    public override bool CreateU16(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<short, FProperty>(out NewProperty, Name, Offset, "UInt16Property", Visibility);
    
    public override bool CreateU32(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<int, FProperty>(out NewProperty, Name, Offset, "UInt32Property", Visibility);
    
    public override bool CreateU64(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<long, FProperty>(out NewProperty, Name, Offset, "UInt64Property", Visibility);
    
    public override bool CreateF32(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<float, FProperty>(out NewProperty, Name, Offset, "FloatProperty", Visibility);
    
    public override bool CreateF64(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<double, FProperty>(out NewProperty, Name, Offset, "DoubleProperty", Visibility);
    
    public override bool CreateName(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<FName, FProperty>(out NewProperty, Class, Name, Offset, "NameProperty", Visibility);
    
    public override bool CreateName(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateCopyPropertyInner<FName, FProperty>(out NewProperty, Name, Offset, "NameProperty", Visibility);
    
    public override bool CreateString(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateStringPropertyInner<FName, FProperty>(out NewProperty, Class, Name, Offset, "StrProperty", Visibility);
    
    public override bool CreateString(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateStringPropertyInner<FName, FProperty>(out NewProperty, Name, Offset, "StrProperty", Visibility);
    
    public override bool CreateText(out IFProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateTextPropertyInner<FName, FProperty>(out NewProperty, Class, Name, Offset, "TextProperty", Visibility);
    
    public override bool CreateText(out IFProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility) 
        => CreateTextPropertyInner<FName, FProperty>(out NewProperty, Name, Offset, "TextProperty", Visibility);

    protected abstract void SetPropertySuperFieldsUObject(IFField Field, string Name, IUStruct ClassReflection,
        FieldClassGlobal PropertyClass);
    
    protected override void SetPropertySuperFields(IFField Field, string Name, IUStruct ClassReflection,
        FieldClassGlobal PropertyClass) => SetPropertySuperFieldsUObject(Field, Name, ClassReflection, PropertyClass);

    protected abstract void SetPropertyFieldsInner<T>(IFProperty Property, int Offset,
        PropertyVisibility Visibility, PropertyBuilderFlags PropertyFlags);

    private PropertyBuilderFlags FromPropertyFuncParam(PropertyFuncParam ParamType)
    {
        return ParamType switch
        {
            PropertyFuncParam.None => PropertyBuilderFlags.FuncParam,
            PropertyFuncParam.Return => PropertyBuilderFlags.FuncParam | PropertyBuilderFlags.Return,
            PropertyFuncParam.RefParam => PropertyBuilderFlags.FuncParam | PropertyBuilderFlags.RefParam,
            PropertyFuncParam.NOT_A_PARAM => 0,
        };
    }

    private void SetPropertyFields_FuncParam<T>(IFProperty Property, int Offset, 
        PropertyVisibility Visibility, PropertyBuilderFlags PropertyFlags, PropertyFuncParam ParamType)
    {
        PropertyFlags |= FromPropertyFuncParam(ParamType);
        SetPropertyFieldsInner<T>(Property, Offset, Visibility, PropertyFlags);
    }
    
    protected override void SetCopyPropertyFields<T>(IFProperty Property, int Offset, 
        PropertyVisibility Visibility, PropertyFuncParam ParamType)
    {
        var PropertyFlags = PropertyBuilderFlags.NoCtor | PropertyBuilderFlags.Copy | PropertyBuilderFlags.NoDtor;
        SetPropertyFields_FuncParam<T>(Property, Offset, Visibility, PropertyFlags, ParamType);
    }

    protected override void SetStringPropertyFields<T>(IFProperty Property, int Offset,
        PropertyVisibility Visibility, PropertyFuncParam ParamType)
        => SetPropertyFields_FuncParam<T>(Property, Offset, Visibility, PropertyBuilderFlags.NoCtor, ParamType);
    
    protected override void SetTextPropertyFields<T>(IFProperty Property, int Offset,
        PropertyVisibility Visibility, PropertyFuncParam ParamType)
        => SetPropertyFields_FuncParam<T>(Property, Offset, Visibility, PropertyBuilderFlags.None, ParamType);

    protected abstract bool CreateStructInner(out IFStructProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IUScriptStruct ScriptStruct);
    
    public override bool CreateStruct<TField>(out IFStructProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!TryGetClassAndProperty(Class, "StructProperty", out var ClassReflection, out var PropertyClass)
            || !Classes.GetScriptStructInfoFromType<TField>(out var ScriptStruct))
            return false;
        return CreateStructInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, ClassReflection, PropertyClass!, ScriptStruct!);
    }
    
    public override bool CreateStruct<TField>(out IFStructProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("StructProperty", out var PropertyClass)
            || !Classes.GetScriptStructInfoFromType<TField>(out var ScriptStruct))
            return false;
        return CreateStructInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass!, ScriptStruct!);
    }
    
    public override bool CreateStruct(out IFStructProperty? NewProperty, string Name, string TypeName, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("StructProperty", out var PropertyClass)
            || !Classes.GetScriptStructInfoFromName($"F{TypeName}", out var ScriptStruct))
            return false;
        return CreateStructInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass!, ScriptStruct!);
    }
    
    public override bool CreateStruct(out IFStructProperty? NewProperty, IUFunction Function, string Name, 
        string TypeName, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType)
    {
        NewProperty = null;
        if (!GetProperty("StructProperty", out var PropertyClass)
            || !Classes.GetScriptStructInfoFromName($"F{TypeName}", out var ScriptStruct))
            return false;
        return CreateStructInner(out NewProperty, Name, Offset, Visibility, FromPropertyFuncParam(ParamType), Function, PropertyClass!, ScriptStruct!);
    }

    protected abstract bool CreateObjectInner(
        out IFObjectProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IUClass FieldClass);
    
    public override bool CreateObject<TField>(out IFObjectProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!TryGetClassAndProperty(Class, "ObjectProperty", out var ClassReflection, out var PropertyClass)
            || !Classes.GetClassInfoFromClass<TField>(out var FieldClass))
            return false;
        return CreateObjectInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, ClassReflection, PropertyClass!, FieldClass!);
    }

    public override bool CreateObject<TField>(out IFObjectProperty? NewProperty, string Name, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("ObjectProperty", out var PropertyClass)
            || !Classes.GetClassInfoFromClass<TField>(out var Class))
            return false;
        return CreateObjectInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass!, Class!);
    }
    
    public override bool CreateObject(out IFObjectProperty? NewProperty, string Name, string TypeName, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("ObjectProperty", out var PropertyClass)
            || !Classes.GetClassInfoFromName($"U{TypeName}", out var Class))
            return false;
        return CreateObjectInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass!, Class!);
    }
    
    public override bool CreateObject(out IFObjectProperty? NewProperty, IUFunction Function, string Name,
        string TypeName, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType)
    {
        NewProperty = null;
        if (!GetProperty("ObjectProperty", out var PropertyClass)
            || !Classes.GetClassInfoFromName($"U{TypeName}", out var Class))
            return false;
        return CreateObjectInner(out NewProperty, Name, Offset, Visibility, FromPropertyFuncParam(ParamType), Function, PropertyClass!, Class!);
    }

    protected abstract bool CreateArrayInner(
        out IFArrayProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IFProperty Inner);
    
    public override bool CreateArray(out IFArrayProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility,
        IFProperty Inner)
    {
        NewProperty = null;
        if (!TryGetClassAndProperty(Class, "ArrayProperty", out var ClassReflection, out var PropertyClass))
            return false;
        return CreateArrayInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, ClassReflection, PropertyClass!, Inner);
    }
    
    public override bool CreateArray(out IFArrayProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility,
        IFProperty Inner)
    {
        NewProperty = null;
        if (!GetProperty("ArrayProperty", out var PropertyClass))
            return false;
        return CreateArrayInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass!, Inner);
    }
    
    public override bool CreateArray(out IFArrayProperty? NewProperty, IUFunction Function, string Name,
        int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType, IFProperty Inner)
    {
        NewProperty = null;
        if (!GetProperty("ArrayProperty", out var PropertyClass))
            return false;
        return CreateArrayInner(out NewProperty, Name, Offset, Visibility, FromPropertyFuncParam(ParamType), Function, PropertyClass!, Inner);
    }
    
    protected abstract bool CreateMapInner(
        out IFMapProperty? NewProperty, 
        string Name, 
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IFProperty Key,
        IFProperty Value);
    
    public override bool CreateMap(out IFMapProperty? NewProperty, string Class, string Name, int Offset, PropertyVisibility Visibility,
        IFProperty Key, IFProperty Value)
    {
        NewProperty = null;
        if (!TryGetClassAndProperty(Class, "MapProperty", out var ClassReflection, out var PropertyClass))
            return false;
        return CreateMapInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, ClassReflection, PropertyClass!, Key, Value);
    }
    
    public override bool CreateMap(out IFMapProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility,
        IFProperty Key, IFProperty Value)
    {
        NewProperty = null;
        if (!GetProperty("MapProperty", out var PropertyClass))
            return false;
        return CreateMapInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass!, Key, Value);
    }

    public override bool CreateMap(out IFMapProperty? NewProperty, IUFunction Function, string Name, int Offset,
        PropertyVisibility Visibility, PropertyFuncParam ParamType, IFProperty Key, IFProperty Value)
    {
        NewProperty = null;
        if (!GetProperty("MapProperty", out var PropertyClass))
            return false;
        return CreateMapInner(out NewProperty, Name, Offset, Visibility, FromPropertyFuncParam(ParamType), Function, PropertyClass!, Key, Value);       
    }

    protected abstract bool CreateEnumInner(
        out IFEnumProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IUEnum Enum);
    
    public override bool CreateEnum<TEnum>(out IFEnumProperty? NewProperty, string Class, string Name, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!TryGetClassAndProperty(Class, "EnumProperty", out var ClassReflection, out var PropertyClass)
            || !Classes.GetEnumInfoFromType<TEnum>(out var Enum))
            return false;
        return CreateEnumInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, ClassReflection, PropertyClass, Enum);
    }

    public override bool CreateEnum<TEnum>(out IFEnumProperty? NewProperty, string Name, int Offset, PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("EnumProperty", out var PropertyClass)
            || !Classes.GetEnumInfoFromType<TEnum>(out var Enum))
            return false;
        return CreateEnumInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass, Enum);
    }

    public override bool CreateEnum(out IFEnumProperty? NewProperty, string Name, string TypeName, int Offset,
        PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("EnumProperty", out var PropertyClass)
            || !Classes.GetEnumInfoFromName(TypeName, out var Enum))
            return false;
        return CreateEnumInner(out NewProperty, Name, Offset, Visibility, PropertyBuilderFlags.None, null, PropertyClass, Enum);
    }
    
    public override bool CreateEnum(out IFEnumProperty? NewProperty, IUFunction Function, string Name, 
        string TypeName, int Offset, PropertyVisibility Visibility, PropertyFuncParam ParamType)
    {
        NewProperty = null;
        if (!GetProperty("EnumProperty", out var PropertyClass)
            || !Classes.GetEnumInfoFromName(TypeName, out var Enum))
            return false;
        return CreateEnumInner(out NewProperty, Name, Offset, Visibility, FromPropertyFuncParam(ParamType), Function, PropertyClass!, Enum!);
    }

    private int GetOffsetForNextParameter(IUFunction function, int typeAlign)
    {
        var LastProperty = function.ChildProperties.Any() ? Factory.CreateFProperty(function.ChildProperties.Last().Ptr) : null;
        return LastProperty != null ? (LastProperty.Offset_Internal + LastProperty.ElementSize + (typeAlign - 1)) & ~(typeAlign - 1) : 0;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Align<T> where T : unmanaged
    {
        private byte _Padding;
        private T Type;
    }

    private int AlignOf(Type type)
    {
        var typeToAlign = typeof(Align<>).MakeGenericType(type);
        return (int)Marshal.OffsetOf(typeToAlign, "Type");
    }

    public override bool AddI8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<byte, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(byte)), 
            "Int8Property", ParamType);

    public override bool AddI16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<short, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(short)),
            "Int16Property", ParamType);
    
    public override bool AddI32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<int, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(int)), 
            "IntProperty", ParamType);

    public override bool AddI64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<long, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(long)),
            "Int64Property", ParamType);
    
    public override bool AddU8Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<byte, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(byte)), 
            "Int8Property", ParamType);

    public override bool AddU16Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<short, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(short)),
            "UInt16Property", ParamType);
    
    public override bool AddU32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<int, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(int)), 
            "UInt32Property", ParamType);

    public override bool AddU64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<long, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(long)),
            "UInt64Property", ParamType);
    
    public override bool AddF32Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<float, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(float)), 
            "FloatProperty", ParamType);

    public override bool AddF64Parameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<double, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(double)),
            "DoubleProperty", ParamType);

    public override bool AddCBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out)
        => CreateBoolPropertyInner(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(bool)), 
            ParamType, new(1, 255));

    public override bool AddBitBoolParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out)
    {
        var lastProp = function.PropertyLink.Any() ? function.PropertyLink.Last() : null;
        if (lastProp == null)
            return CreateBoolPropertyInner(out Out, function, Name, 0, ParamType, new(1, 1));
        if (lastProp.ClassPrivate.Name == "BoolProperty")
        {
            var boolProp = Factory.CreateFBoolProperty(lastProp.Ptr);
            var byteOffset = boolProp.FieldMask switch
            {
                byte.MaxValue => boolProp.Offset_Internal + 1,
                var v => boolProp.Offset_Internal + (v < 0x80 ? 0 : 1)
            };
            var bitOffset = boolProp.FieldMask switch
            {
                byte.MaxValue => (byte)1,
                var v => (byte)(v < 0x80 ? v << 1 : 1)
            };
            var mask = new BooleanMask(bitOffset, bitOffset);
            return CreateBoolPropertyInner(out Out, function, Name, byteOffset, ParamType, mask);
        }
        return CreateBoolPropertyInner(out Out, function, Name, lastProp.Offset_Internal + 1, ParamType, new(1, 1));
    }
    
    public override unsafe bool AddNameParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateCopyPropertyInner<FName, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(FName)),
            "NameProperty", ParamType);
    
    public override unsafe bool AddStringParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateStringPropertyInner<FString, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(nint)),
            "StrProperty", ParamType);
    
    public override unsafe bool AddTextParameter(IUFunction function, string Name, PropertyFuncParam ParamType, out IFProperty? Out)
        => CreateStringPropertyInner<nint, FProperty>(out Out, function, Name, GetOffsetForNextParameter(function, sizeof(nint)),
            "TextProperty", ParamType);

    public override bool AddStructParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type CSharpType, out IFProperty? Out)
    {
        var result = CreateStruct(out var Prop, function, Name, CSharpType.Name[1..], 
            GetOffsetForNextParameter(function, AlignOf(CSharpType)), PropertyVisibility.Public, ParamType);
        Out = Prop;
        return result;
    }
    
    public override unsafe bool AddObjectParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type? CSharpType, out IFProperty? Out)
    {
        var typeName = (CSharpType?.GetElementType() ?? CSharpType)?.Name[1..] ?? "Object";
        if (typeName.EndsWith("_Repr")) typeName = typeName[..^5];
        var result = CreateObject(out var Prop, function, Name, typeName, 
            GetOffsetForNextParameter(function, sizeof(nint)), PropertyVisibility.Public, ParamType);
        Out = Prop;
        return result;
    }
    
    public override unsafe bool AddClassParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        out IFProperty? Out)
    {
        var result = CreateClass(out var Prop, function, Name,
            GetOffsetForNextParameter(function, sizeof(nint)), PropertyVisibility.Public, ParamType);
        Out = Prop;
        return result;
    }
    
    public override unsafe bool AddArrayParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        IFProperty Inner, out IFProperty? Out)
    {
        var result = CreateArray(out var Prop, function, Name,
            GetOffsetForNextParameter(function, sizeof(nint)), PropertyVisibility.Public, ParamType, Inner);
        Out = Prop;
        return result;
    }

    public override unsafe bool AddMapParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        IFProperty Key, IFProperty Value, out IFProperty? Out)
    {
        var result = CreateMap(out var Prop, function, Name,
            GetOffsetForNextParameter(function, sizeof(nint)), PropertyVisibility.Public, ParamType,
            Key, Value);
        Out = Prop;
        return result;       
    }
    
    public override bool AddEnumParameter(IUFunction function, string Name, PropertyFuncParam ParamType,
        Type CSharpType, out IFProperty? Out)
    {
        var result = CreateEnum(out var Prop, function, Name, CSharpType.Name, 
            GetOffsetForNextParameter(function, AlignOf(CSharpType)), PropertyVisibility.Public, ParamType);
        Out = Prop;
        return result;
    }
}