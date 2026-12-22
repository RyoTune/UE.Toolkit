using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UObjectBase = UE.Toolkit.Core.Types.Unreal.UE4_27_2.UObjectBase;

namespace UE.Toolkit.Core.Types.Unreal.UE5_5_4;

[StructLayout(LayoutKind.Explicit, Size = 0x50)]
public unsafe struct UPackage
{
    [FieldOffset(0x0)] public UObjectBase Super;
    [FieldOffset(0x2c)] public EPackageFlags PackageFlagsPrivate;
    [FieldOffset(0x30)] public ulong PackageId;
    [FieldOffset(0x48)] public FAdditionalInfo* AdditionalInfo;
}

[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public struct FAdditionalInfo
{
    [FieldOffset(0x28)] public ulong FileSize;
}