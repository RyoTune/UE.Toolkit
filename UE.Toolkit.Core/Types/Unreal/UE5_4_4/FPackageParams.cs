using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

[StructLayout(LayoutKind.Sequential)]
public struct FPackageParams
{
    public nint NameUTF8;
    public nint SingletonFuncArray;
    public int NumSingletons;
    public uint PackageFlags;
    public uint BodyCRC;
    public uint DeclarationsCRC;
}