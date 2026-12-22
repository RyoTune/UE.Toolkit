namespace UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

[Flags]
public enum FunctionParam
{
    None = 0,
    /// Does not call FreeParam on non-reference params
    /// Use this if you are passing one of the parameters as the return value
    SuppressDispose = 1 << 0 
}