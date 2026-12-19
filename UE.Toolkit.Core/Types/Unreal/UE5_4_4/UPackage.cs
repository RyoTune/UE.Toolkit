using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

[StructLayout(LayoutKind.Explicit, Size = 0x80)]
public struct UPackage
{
    [FieldOffset(0x0)] public UObjectBase Super;
    [FieldOffset(0x2c)] public EPackageFlags PackageFlagsPrivate;
    [FieldOffset(0x30)] public ulong PackageId;
    [FieldOffset(0x68)] public ulong FileSize;   
    [FieldOffset(0x70)] public FName FileName;
}