using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using EPropertyFlags = UE.Toolkit.Core.Types.Unreal.UE5_4_4.EPropertyFlags;

namespace UE.Toolkit.Reloaded.Reflection;

public interface IPropertyFlagsBuilder
{
    EPropertyFlags CreatePropertyFlags(PropertyVisibility Visibility, PropertyBuilderFlags InFlags);
    void SkipInitializationForNextProperty();
}

public abstract class DefaultPropertyFlagsBuilder : IPropertyFlagsBuilder
{
    protected PropertyBuilderFlags FlagsForNextProperty;

    public virtual void SkipInitializationForNextProperty() => FlagsForNextProperty |= PropertyBuilderFlags.Skip;
    
    public virtual EPropertyFlags CreatePropertyFlags(PropertyVisibility Visibility, PropertyBuilderFlags InFlags)
    {
        // var ListFlags = FlagsForNextProperty != PropertyBuilderFlags.None;
        InFlags |= FlagsForNextProperty;
        FlagsForNextProperty = PropertyBuilderFlags.None;
        var Flags = InFlags.HasFlag(PropertyBuilderFlags.FuncParam)
            ? EPropertyFlags.CPF_Parm
            : EPropertyFlags.CPF_Edit | EPropertyFlags.CPF_BlueprintVisible;
        if (InFlags.HasFlag(PropertyBuilderFlags.NoCtor)) Flags |= EPropertyFlags.CPF_ZeroConstructor;
        if (InFlags.HasFlag(PropertyBuilderFlags.Copy)) Flags |= EPropertyFlags.CPF_IsPlainOldData;
        if (InFlags.HasFlag(PropertyBuilderFlags.NoDtor)) Flags |= EPropertyFlags.CPF_NoDestructor;
        if (InFlags.HasFlag(PropertyBuilderFlags.Hash)) Flags |= EPropertyFlags.CPF_HasGetValueTypeHash;
        if (InFlags.HasFlag(PropertyBuilderFlags.Skip)) Flags |= EPropertyFlags.CPF_NonPIEDuplicateTransient | EPropertyFlags.CPF_ContainsInstancedReference;
        if (InFlags.HasFlag(PropertyBuilderFlags.RefParam)) Flags |= EPropertyFlags.CPF_OutParm;
        if (InFlags.HasFlag(PropertyBuilderFlags.Return)) Flags |= EPropertyFlags.CPF_ReturnParm;
        Flags |= Visibility switch
        {
            PropertyVisibility.Public => EPropertyFlags.CPF_NativeAccessSpecifierPublic,
            PropertyVisibility.Protected => EPropertyFlags.CPF_NativeAccessSpecifierProtected,
            _ => EPropertyFlags.CPF_NativeAccessSpecifierPrivate,
        };
        return Flags;
    }
}