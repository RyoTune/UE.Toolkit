using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types;
using UE.Toolkit.Core.Types.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
// using UE.Toolkit.Core.Types.Unreal.UE5_6_1;
using UE.Toolkit.Interfaces;
using FField = UE.Toolkit.Core.Types.Unreal.UE5_7_4.FField;
using FFieldClass = UE.Toolkit.Core.Types.Unreal.UE5_7_4.FFieldClass;
using FStructProperty = UE.Toolkit.Core.Types.Unreal.UE5_7_4.FStructProperty;
using UStruct = UE.Toolkit.Core.Types.Unreal.UE5_7_4.UStruct;
using UScriptStruct = UE.Toolkit.Core.Types.Unreal.UE5_7_4.UScriptStruct;
// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Reloaded.Reflection.UE5_7_4;

public class PropertyFactory(IUnrealFactory factory, IUnrealMemory memory, 
    IUnrealClasses classes, IPropertyFlagsBuilder flags)
    : PropertyFactoryDefault(factory, memory, classes, flags)
{
    
    private static unsafe void InsertPropertyLink(IFProperty Target, IFProperty Prop)
    {
        var pProperty = (FProperty*)Prop.Ptr;
        var pTargetProp = (FProperty*)Target.Ptr;
        pTargetProp->PropertyLinkNext = pProperty;
        ((FField*)pTargetProp)->Next = (FField*)pProperty;
    }

    protected override unsafe void LinkToPropertyList(IFProperty Property, IUStruct? Reflect)
    {
        var pProperty = (FProperty*)Property.Ptr;
        pProperty->PropertyLinkNext = null;
        pProperty->NextRef = null;
        pProperty->DestructorLinkNext = null;
        pProperty->PostConstructLinkNext = null;
        
        if (Reflect == null) return;
        var pClass = (UClass*)Reflect.Ptr;
        // Is this the only field?
        if (!AnyDirectlyDefinedProperties(Reflect))
        {
            if (Reflect.PropertyLink.Any())
            {
                var TargetProp = Reflect.PropertyLink.First();
                InsertPropertyLink(Property, TargetProp);
            }
            ((UStruct*)pClass)->PropertyLink = pProperty;
            ((UStruct*)pClass)->ChildProperties = (FField*)pProperty;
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
        pField->VTable = PropertyClass.Vtable;
        pField->ClassPrivate = (FFieldClass*)PropertyClass.Params.Ptr;
        pField->Next = null;
        pField->NamePrivate = new FName(Name);
        pField->FlagsPrivate = EObjectFlags.RF_Public | EObjectFlags.RF_MarkAsNative | EObjectFlags.RF_Transient;
    }

    protected override unsafe void SetPropertySuperFieldsUObject(IFField Field, string Name, IUStruct ClassReflection,
        FieldClassGlobal PropertyClass)
    {
        SetPropertySuperFieldsNoOwner(Field, Name, PropertyClass);
        var pField = (FField*)Field.Ptr;
        pField->Owner.Object = (UObjectBase*)(ClassReflection.Ptr + 1); // UClass*
    }
    
    protected override void SetPropertySuperFields(IFField Field, string Name, IUStruct ClassReflection,
        FieldClassGlobal PropertyClass) => SetPropertySuperFieldsUObject(Field, Name, ClassReflection, PropertyClass);
    
    private unsafe void SetPropertyFieldDefaults(FProperty* pProperty, int Offset)
    {
        pProperty->RepIndex = 0;
        pProperty->BlueprintReplicationCondition = 0;
        pProperty->Offset_Internal = Offset;
    }
    
    protected override unsafe void SetPropertyFieldsInner<T>(IFProperty Property, int Offset, 
        PropertyVisibility Visibility, PropertyBuilderFlags PropertyFlags)
    {
        var pProperty = (FProperty*)Property.Ptr;
        pProperty->ArrayDim = 1;
        pProperty->ElementSize = Marshal.SizeOf<T>();
        pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyFlags);
        SetPropertyFieldDefaults(pProperty, Offset);
    }
    
    protected override unsafe void SetBoolPropertyFields(IFBoolProperty Property, BooleanMask Mask) 
    {
        var pBoolProperty = (FBoolProperty*)Property.Ptr;
        pBoolProperty->FieldSize = (byte)Marshal.SizeOf<byte>();
        pBoolProperty->ByteOffset = 0;
        pBoolProperty->ByteMask = Mask.ByteMask;
        pBoolProperty->FieldMask = Mask.FieldMask;       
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
            pProperty->ArrayDim = 1;
            pProperty->ElementSize = ScriptStruct.PropertiesSize; // FExampleStruct mExampleField; 
            pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyFlags);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FStructProperty*)NewProperty.Ptr)->Struct = (UScriptStruct*)ScriptStruct.Ptr; }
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
            pProperty->ArrayDim = 1;
            pProperty->ElementSize = Marshal.SizeOf<nint>();
            pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyBuilderFlags.None);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        LinkToPropertyList(NewProperty, null);
        unsafe { ((FObjectProperty*)NewProperty.Ptr)->PropertyClass = (UClass*)FieldClass!.Ptr; } // Our "class"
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
            pProperty->ArrayDim = 1;
            pProperty->ElementSize = Marshal.SizeOf<nint>();
            // For ObjectProperty:  UExampleClass* pExampleObject;
            // For ClassProperty:  TSubclassOf<class UExampleClass> pExampleClass;
            pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyFlags);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FObjectProperty*)NewProperty.Ptr)->PropertyClass = (UClass*)FieldClass.Ptr; }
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
            pProperty->ArrayDim = 1;
            pProperty->ElementSize = 0x10; // sizeof(TArray<T>)
            pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyFlags | PropertyBuilderFlags.NoCtor);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FArrayProperty*)Alloc)->Inner = (FProperty*)Inner.Ptr; }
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
            pProperty->ArrayDim = 1;
            pProperty->ElementSize = 0x50; // sizeof(TMap<K, V>), usually
            pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyFlags | PropertyBuilderFlags.NoCtor);
            SetPropertyFieldDefaults(pProperty, Offset);
        }
        unsafe { ((FMapProperty*)Alloc)->KeyProp = (FProperty*)Key.Ptr; }
        unsafe { ((FMapProperty*)Alloc)->ValueProp = (FProperty*)Value.Ptr; }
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
            pProperty->ArrayDim = 1;
            pProperty->ElementSize = Enum.SizeOf();
            pProperty->PropertyFlags = Flags.CreatePropertyFlags(Visibility, PropertyFlags | PropertyBuilderFlags.NoCtor);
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
        unsafe { ((FEnumProperty*)Alloc)->UnderlyingProp = (FProperty*)ReprProp.Ptr; }
        unsafe { ((FEnumProperty*)Alloc)->Enum = (UEnum*)Enum.Ptr; }
        LinkToPropertyList(NewProperty, ClassReflection);
        ReprProp.SetOwnerFField(NewProperty);
        return true;
    }
}