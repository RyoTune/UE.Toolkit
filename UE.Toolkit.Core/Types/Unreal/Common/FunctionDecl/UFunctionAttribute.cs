using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

namespace UE.Toolkit.Core.Types.Unreal.Common.FunctionDecl;

[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class UFunctionAttribute(PropertyFunction propertyFunction) : Attribute
{
    public PropertyFunction PropertyFunction { get; } = propertyFunction;
}