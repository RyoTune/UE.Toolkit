namespace UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

[Flags]
public enum PropertyFunction
{
    None = 0,
    Static = 1 << 0,
    Pure = 1 << 1,
    Virtual = 1 << 2,
    Const = 1 << 3,
}