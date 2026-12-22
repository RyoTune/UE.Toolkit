namespace UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

public interface IFFrame : IPtr
{
    IUFunction? Node { get; }
    IUObject? Object { get; }
    nint Code { get; set; }
    IFProperty? MostRecentProperty { get; }
    nint MostRecentPropertyAddress { get; set; }
    IFFrame? PreviousFrame { get; }
    nint OutParms { get; }
    IFField? PropertyChainForCompiledIn { get; set; }
    IUFunction? CurrentNativeFunction { get; }
}