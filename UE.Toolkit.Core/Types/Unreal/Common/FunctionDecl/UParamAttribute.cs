namespace UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;

[AttributeUsage(AttributeTargets.Parameter)]
public class UParamAttribute(string overrideType, bool byRef) : Attribute
{
    public string OverrideType { get; } = overrideType;
    public bool ByRef { get; } = byRef;
}