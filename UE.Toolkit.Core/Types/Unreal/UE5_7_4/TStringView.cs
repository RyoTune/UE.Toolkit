using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE5_7_4;

[StructLayout(LayoutKind.Sequential)]
public struct TStringView(string text)
{
    public nint DataPtr = Marshal.StringToHGlobalUni(text + '\0');
    public int Size = text.Length;
}