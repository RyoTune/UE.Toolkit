using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using FGuid = UE.Toolkit.Core.Types.Unreal.UE5_4_4.FGuid;
using FName = UE.Toolkit.Core.Types.Unreal.UE5_4_4.FName;

namespace UE.Toolkit.Core.Types.Unreal.UE4_27_2;

[StructLayout(LayoutKind.Explicit, Size = 0xa0)]
public struct UPackage
{
    [FieldOffset(0x0)] public UObjectBase Super;
    [FieldOffset(0x30)] public FGuid Guid;
    [FieldOffset(0x50)] public EPackageFlags PackageFlagsPrivate;
    [FieldOffset(0x58)] public ulong PackageId;
    [FieldOffset(0x64)] public FName FileName;
    [FieldOffset(0x90)] public ulong FileSize;
}