namespace UE.Toolkit.Core.Types.Unreal.Common.GeneratedTypes;

public interface ITypeRepr<TRepr> where TRepr : unmanaged
{
    unsafe TRepr* Repr { get; }
}