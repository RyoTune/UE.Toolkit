using UE.Toolkit.Core.Types.Unreal.Common;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.UE4_27_2;
using UE.Toolkit.Interfaces;
using UE.Toolkit.Reloaded.Reflection;
using UE.Toolkit.Reloaded.Reflection.UE4_27_2;
using UE.Toolkit.Reloaded.Unreal;

// ReSharper disable InconsistentNaming

namespace UE.Toolkit.Reloaded.Common.GameConfigs.Games;

public class UE4_27_2_P3R : UE5_4_4_ClairObscur
{
    public override string Id => "P3R";
    public override IUnrealFactory Factory { get; } = new UnrealFactory();
    public override IUnrealMemory Memory { get; } = new UnrealMemory();
    public override IPropertyFlagsBuilder FlagsBuilder { get; } = new PropertyFlagsBuilder();

    public override BasePropertyFactory PropertyFactory(IUnrealClasses classes)
        => new PropertyFactory(Factory, Memory, classes, FlagsBuilder);

    public override BaseTypeFactory TypeFactory(IUnrealClasses classes)
        => new TypeFactory(Factory, Memory, classes, FlagsBuilder);
    
    public override BaseUObjectTypeFactory UObjectTypeFactory(IUnrealClasses classes, IUnrealObjects objects, 
        BaseTypeFactory typeFactory)
        => new UObjectTypeFactory_UE4(Factory, Memory, classes, objects, typeFactory);
    
    public override Type GetFText() => typeof(UE.Toolkit.Core.Types.Unreal.UE4_27_2.FText);

    public override unsafe int GetFTextSize() => sizeof(UE.Toolkit.Core.Types.Unreal.UE4_27_2.FText);
    
    public override unsafe ISoftObjectPath IntoSoftObjectPath(nint ptr)
        => new UE.Toolkit.Core.Types.Unreal.UE4_27_2.SoftObjectPath(
            new((UE.Toolkit.Core.Types.Unreal.UE4_27_2.FSoftObjectPath*)ptr));
    
    public override unsafe ITransform CreateTransform(UE.Toolkit.Core.Types.Unreal.UE5_4_4.FTransform transform)
    {
        var pTransform = (UE.Toolkit.Core.Types.Unreal.UE4_27_2.FTransform*)Memory.Malloc(sizeof(UE.Toolkit.Core.Types.Unreal.UE4_27_2.FTransform), 16);
        pTransform->Position = transform.Position.AsVector4();
        pTransform->Rotation = transform.Rotation.AsQuaternion();
        pTransform->Scale3D = transform.Scale3D.AsVector4();
        return new UE.Toolkit.Core.Types.Unreal.UE4_27_2.Transform(new(pTransform));
    }
    
    public override IRegisterBlueprintMethods CreateRegisterBlueprintMethods()
        => new RegisterBlueprintMethodsIoStoreUE4();
}