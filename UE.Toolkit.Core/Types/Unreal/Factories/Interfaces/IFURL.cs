using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

public interface IFURL : IPtr
{
    string Protocol { get; }
    string Host { get; }
    int Port { get; }
    int Valid { get; }
    string Map { get; }
    string RedirectURL { get; }
    TArrayList<FString> Op { get; }
    string Portal { get; }
}