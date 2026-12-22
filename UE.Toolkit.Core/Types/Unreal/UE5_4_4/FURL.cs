using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

[StructLayout(LayoutKind.Sequential)]
public struct FURL
{
    public FString Protocol;
    public FString Host;
    public int Port;
    public int Valid;
    public FString Map;
    public FString RedirectURL;
    public TArray<FString> Op;
    public FString Portal;
}