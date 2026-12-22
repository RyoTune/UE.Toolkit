using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Core.Types.Unreal.UE5_0_3;

[StructLayout(LayoutKind.Explicit, Size = 0x90)]
public struct UPackage
{
    [FieldOffset(0x0)] public UObjectBase Super;
    [FieldOffset(0x2c)] public FGuid Guid;
    [FieldOffset(0x3c)] public EPackageFlags PackageFlagsPrivate;
    [FieldOffset(0x40)] public ulong PackageId;
    [FieldOffset(0x78)] public ulong FileSize;   
    [FieldOffset(0x80)] public FName FileName;
}