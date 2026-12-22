using UE.Toolkit.Core.Types.Unreal.Common;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.UE5_0_3;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Reflection;
using UE.Toolkit.Reloaded.Reflection.UE5_2_1;
using UE.Toolkit.Reloaded.Unreal;

namespace UE.Toolkit.Reloaded.Common.GameConfigs.Games;

public class UE5_0_3 : UE5_4_4_ClairObscur
{
    public override string Id => "UE5_0_3";
    public override IUnrealFactory Factory { get; } = new UnrealFactory();
    public override IUnrealMemory Memory { get; } = new UnrealMemory();
    public override IPropertyFlagsBuilder FlagsBuilder { get; } = new PropertyFlagsBuilder();

    public override BasePropertyFactory PropertyFactory(IUnrealClasses classes)
        => new PropertyFactory(Factory, Memory, classes, FlagsBuilder);

    public override BaseTypeFactory TypeFactory(IUnrealClasses classes)
        => new UE.Toolkit.Reloaded.Reflection.UE4_27_2.TypeFactory(Factory, Memory, classes, FlagsBuilder);
    
    public virtual BaseUObjectTypeFactory UObjectTypeFactory(IUnrealClasses classes, IUnrealObjects objects, 
        BaseTypeFactory typeFactory)
        => new UObjectTypeFactory_UE5_Legacy(Factory, Memory, classes, objects, typeFactory);
    
    public override Type GetFText() => typeof(UE.Toolkit.Core.Types.Unreal.UE4_27_2.FText);

    public override unsafe int GetFTextSize() => sizeof(UE.Toolkit.Core.Types.Unreal.UE4_27_2.FText);
    
    public override unsafe ISoftObjectPath IntoSoftObjectPath(nint ptr)
        => new UE.Toolkit.Core.Types.Unreal.UE4_27_2.SoftObjectPath(
            new((UE.Toolkit.Core.Types.Unreal.UE4_27_2.FSoftObjectPath*)ptr));
    
    public override IRegisterBlueprintMethods CreateRegisterBlueprintMethods()
        => new RegisterBlueprintMethodsIoStoreUE4();
}