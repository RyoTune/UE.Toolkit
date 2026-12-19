namespace UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;

[AttributeUsage(AttributeTargets.Parameter)]
public class UParamAttribute(Factories.Interfaces.FunctionParam param /*string overrideType, bool byRef*/) : Attribute
{
    public Factories.Interfaces.FunctionParam FunctionParam { get; } = param;
    // public string OverrideType { get; } = overrideType;
    // public bool ByRef { get; } = byRef;
}