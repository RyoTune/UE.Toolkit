using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;
using FField = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FField;
using FName = UE.Toolkit.Core.Types.Unreal.UE5_4_4.FName;
using EObjectFlags = UE.Toolkit.Core.Types.Unreal.UE5_4_4.EObjectFlags;
using FArrayProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FArrayProperty;
using FBoolProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FBoolProperty;
using FEnumProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FEnumProperty;
using FFieldClass = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FFieldClass;
using FMapProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FMapProperty;
using FObjectProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FObjectProperty;
using FProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FProperty;
using FStructProperty = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FStructProperty;
using UClass = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UClass;
using UEnum = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UEnum;
using UFunction = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UFunction;
using UObjectBase = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UObjectBase;
using UScriptStruct = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UScriptStruct;
using UStruct = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UStruct;
// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Reloaded.Reflection.UE4_27_2;

public class PropertyFactory(IUnrealFactory factory, IUnrealMemory memory, 
    IUnrealClasses classes, IPropertyFlagsBuilder flags)
    : PropertyFactoryDefault(factory, memory, classes, flags)
{

    private static unsafe void InsertPropertyLink(IFProperty Target, IFProperty Prop)
    {
        var pProperty = (FProperty*)Prop.Ptr;
        var pTargetProp = (FProperty*)Target.Ptr;
        pTargetProp->prop_link_next = pProperty;
        ((FField*)pTargetProp)->next = (FField*)pProperty;
    }

    protected override unsafe void LinkToPropertyList(IFProperty Property, IUStruct? Reflect)
    {
        var pProperty = (FProperty*)Property.Ptr;
        pProperty->prop_link_next = null;
        pProperty->next_ref = null;
        pProperty->dtor_link_next = null;
        pProperty->post_ct_link_next = null;

        if (Reflect == null) return;
        var pClass = (UStruct*)Reflect.Ptr;
        // Is this the only field?
        if (!AnyDirectlyDefinedProperties(Reflect))
        {
            if (Reflect.PropertyLink.Any())
            {
                var TargetProp = Reflect.PropertyLink.First();
                InsertPropertyLink(Property, TargetProp);
            }
            pClass->prop_link = pProperty;
            pClass->child_properties = (FField*)pProperty;
        }
        else
        {
            var TargetProp = GetPreviousProperty(Property, Reflect);
            var NextProp = TargetProp.PropertyLinkNext.Any() ? TargetProp.PropertyLinkNext.First() : null;
            InsertPropertyLink(TargetProp, Property);
            if (NextProp != null) InsertPropertyLink(Property, NextProp);
        }
    }

    internal override unsafe void LinkToFunctionList(IUFunction Function, IUClass Reflect)
    {
        var funcMapDict = new TMapDictionary<FName, Ptr<UFunction>>((TMap<FName, Ptr<UFunction>>*)Reflect.FuncMap, Memory);
        var pNewFunction = new Ptr<UFunction>((UFunction*)Function.Ptr);
        funcMapDict.AddValue(Function.NamePrivate, pNewFunction);
    }
    
    protected override unsafe void SetPropertySuperFieldsNoOwner(IFField Field, string Name, FieldClassGlobal PropertyClass)
    {
        var pField = (FField*)Field.Ptr;
        pField->_vtable = PropertyClass.Vtable;
        pField->class_private = (FFieldClass*)PropertyClass.Params.Ptr;
        pField->next = null;
        pField->name_private = new FName(Name);
        pField->flags_private = EObjectFlags.RF_Public | EObjectFlags.RF_MarkAsNative | EObjectFlags.RF_Transient;
    }

    protected override unsafe void SetPropertySuperFieldsUObject(IFField Field, string Name, IUStruct ClassReflection,
        FieldClassGlobal PropertyClass)
    {
        SetPropertySuperFieldsNoOwner(Field, Name, PropertyClass);
        var pField = (FField*)Field.Ptr;
        pField->owner.Object = (UObjectBase*)ClassReflection.Ptr; // UClass*
        pField->owner.bIsUObject = true;
    }

    private unsafe void SetPropertyFieldDefaults(FProperty* pProperty, int Offset)
    {
        pProperty->rep_index = 0;
        pProperty->blueprint_rep_cond = 0;
        pProperty->offset_internal = Offset;
        pProperty->rep_notify_func = new();
    }

    protected override unsafe void SetPropertyFieldsInner<T>(IFProperty Property, int Offset,
        PropertyVisibility Visibility, PropertyBuilderFlags PropertyFlags)
    {
        var pProperty = (FProperty*)Property.Ptr;
        pProperty->array_dim = 1;
        pProperty->element_size = Marshal.SizeOf<T>();
        pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyFlags);
        SetPropertyFieldDefaults(pProperty, Offset);       
    }

    protected override unsafe void SetBoolPropertyFields(IFBoolProperty Property, BooleanMask Mask) 
    {
        var pBoolProperty = (FBoolProperty*)Property.Ptr;
        pBoolProperty->field_size = (byte)Marshal.SizeOf<byte>();
        pBoolProperty->byte_offset = 0;
        pBoolProperty->byte_mask = Mask.ByteMask;
        pBoolProperty->field_mask = Mask.FieldMask;       
    }

    protected override bool CreateStructInner(out IFStructProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IUScriptStruct ScriptStruct)
    {
        NewProperty = null;
        var Alloc = Memory.Malloc(Marshal.SizeOf<FStructProperty>(), FIELD_ALIGNMENT);
        NewProperty = Factory.CreateFStructProperty(Alloc);
        if (ClassReflection != null) SetPropertySuperFields(Factory.CreateFField(Alloc), Name, ClassReflection, PropertyClass);
        else SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass);
        unsafe
        {
            var pProperty = (FProperty*)Alloc;
            pProperty->array_dim = 1;
            pProperty->element_size = ScriptStruct.PropertiesSize; // FExampleStruct mExampleField; 
            pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyFlags);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FStructProperty*)NewProperty.Ptr)->struct_data = (UScriptStruct*)ScriptStruct.Ptr; }
        LinkToPropertyList(NewProperty, ClassReflection);
        return true;
    }

    public override bool CreateStructDTSpecial(out IFObjectProperty? NewProperty,
        string Name, string TypeName, int Offset, PropertyVisibility Visibility)
    {
        NewProperty = null;
        if (!GetProperty("ObjectProperty", out var PropertyClass)
            || !Classes.GetScriptStructInfoFromName($"F{TypeName}", out var FieldClass))
            return false;
        var Alloc = Memory.Malloc(Marshal.SizeOf<FObjectProperty>(), FIELD_ALIGNMENT);
        NewProperty = Factory.CreateFObjectProperty(Alloc);
        SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass!);
        unsafe
        {
            var pProperty = (FProperty*)Alloc;
            pProperty->array_dim = 1;
            pProperty->element_size = Marshal.SizeOf<nint>();
            pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyBuilderFlags.None);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FObjectProperty*)NewProperty.Ptr)->prop_class = (UClass*)FieldClass!.Ptr; } // Our "class"
        LinkToPropertyList(NewProperty, null);
        return true;
    }
    
    protected override bool CreateObjectInner(
        out IFObjectProperty? NewProperty, 
        string Name, 
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IUClass FieldClass
    )
    {
        NewProperty = null;
        var Alloc = Memory.Malloc(Marshal.SizeOf<FObjectProperty>(), FIELD_ALIGNMENT);
        NewProperty = Factory.CreateFObjectProperty(Alloc);
        if (ClassReflection != null) SetPropertySuperFields(Factory.CreateFField(Alloc), Name, ClassReflection, PropertyClass);
        else SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass);
        unsafe
        {
            var pProperty = (FProperty*)Alloc;
            pProperty->array_dim = 1;
            pProperty->element_size = Marshal.SizeOf<nint>();
            // For ObjectProperty:  UExampleClass* pExampleObject;
            // For ClassProperty:  TSubclassOf<class UExampleClass> pExampleClass;
            pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyFlags);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FObjectProperty*)NewProperty.Ptr)->prop_class = (UClass*)FieldClass.Ptr; }
        LinkToPropertyList(NewProperty, ClassReflection!);
        return true;
    }

    protected override bool CreateArrayInner(
        out IFArrayProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IFProperty Inner
    )
    {
        var Alloc = Memory.Malloc(Marshal.SizeOf<FArrayProperty>(), FIELD_ALIGNMENT);
        NewProperty = Factory.CreateFArrayProperty(Alloc);
        if (ClassReflection != null) SetPropertySuperFields(Factory.CreateFField(Alloc), Name, ClassReflection, PropertyClass);
        else SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass);
        unsafe
        {
            var pProperty = (FProperty*)Alloc;
            pProperty->array_dim = 1;
            pProperty->element_size = 0x10; // sizeof(TArray<T>)
            pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyFlags | PropertyBuilderFlags.NoCtor);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FArrayProperty*)Alloc)->inner = (FProperty*)Inner.Ptr; }
        LinkToPropertyList(NewProperty, ClassReflection);
        Inner.SetOwnerFField(NewProperty);
        return true;
    }
    
    protected override bool CreateMapInner(
        out IFMapProperty? NewProperty, 
        string Name, 
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IFProperty Key,
        IFProperty Value
    )
    {
        NewProperty = null;
        var Alloc = Memory.Malloc(Marshal.SizeOf<FMapProperty>(), FIELD_ALIGNMENT);
        NewProperty = Factory.CreateFMapProperty(Alloc);
        if (ClassReflection != null) SetPropertySuperFields(Factory.CreateFField(Alloc), Name, ClassReflection, PropertyClass);
        else SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass);
        unsafe
        {
            var pProperty = (FProperty*)Alloc;
            pProperty->array_dim = 1;
            pProperty->element_size = 0x50; // sizeof(TMap<K, V>), usually
            pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyFlags | PropertyBuilderFlags.NoCtor);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FMapProperty*)Alloc)->key_prop = (FProperty*)Key.Ptr; }
        unsafe { ((FMapProperty*)Alloc)->value_prop = (FProperty*)Value.Ptr; }
        LinkToPropertyList(NewProperty, ClassReflection);
        Key.SetOwnerFField(NewProperty);
        Value.SetOwnerFField(NewProperty);
        return true;
    }

    protected override bool CreateEnumInner(
        out IFEnumProperty? NewProperty,
        string Name,
        int Offset,
        PropertyVisibility Visibility,
        PropertyBuilderFlags PropertyFlags,
        IUStruct? ClassReflection,
        FieldClassGlobal PropertyClass,
        IUEnum Enum
    )
    {
        var Alloc = Memory.Malloc(Marshal.SizeOf<FEnumProperty>(), FIELD_ALIGNMENT);
        NewProperty = Factory.CreateFEnumProperty(Alloc);
        if (ClassReflection != null) SetPropertySuperFields(Factory.CreateFField(Alloc), Name, ClassReflection, PropertyClass);
        else SetPropertySuperFieldsNoOwner(Factory.CreateFField(Alloc), Name, PropertyClass);
        unsafe
        {
            var pProperty = (FProperty*)Alloc;
            pProperty->array_dim = 1;
            pProperty->element_size = Enum.SizeOf();
            pProperty->property_flags = Flags.CreatePropertyFlags(Visibility, PropertyFlags | PropertyBuilderFlags.NoCtor);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        IFProperty? ReprProp;
        CreateEnumUnderlyingType CreateNewProp = NewProperty.ElementSize switch
        {
            1 => CreateU8,
            2 => CreateU16,
            4 => CreateU32,
            _ => CreateU64
        };
        CreateNewProp(out ReprProp, Name, 0, Visibility);
        unsafe { ((FEnumProperty*)Alloc)->underlying_type = (FProperty*)ReprProp.Ptr; }
        unsafe { ((FEnumProperty*)Alloc)->enum_data = (UEnum*)Enum.Ptr; }
        LinkToPropertyList(NewProperty, ClassReflection);
        ReprProp.SetOwnerFField(NewProperty);
        return true;
    }
}