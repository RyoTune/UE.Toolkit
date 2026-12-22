// ReSharper disable InconsistentNaming

using UE.Toolkit.Core.Types.Unreal.Common;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Reflection;

namespace UE.Toolkit.Reloaded.Common.GameConfigs;

public interface IGameConfig
{
    string Id { get; }
    IUnrealFactory Factory { get; }
    IUnrealMemory Memory { get; }
    IPropertyFlagsBuilder FlagsBuilder { get; }
    BasePropertyFactory PropertyFactory(IUnrealClasses classes);
    BaseTypeFactory TypeFactory(IUnrealClasses classes);
    BaseUObjectTypeFactory UObjectTypeFactory(IUnrealClasses classes, IUnrealObjects objects, BaseTypeFactory typeFactory);
    Type GetFText();
    int GetFTextSize();
    ISoftObjectPath IntoSoftObjectPath(nint ptr);
    ITransform CreateTransform(UE.Toolkit.Core.Types.Unreal.UE5_4_4.FTransform transform);
    IStaticLoadObjectString CreateStaticLoadObjectPathBuilder();
    IRegisterBlueprintMethods CreateRegisterBlueprintMethods();
}