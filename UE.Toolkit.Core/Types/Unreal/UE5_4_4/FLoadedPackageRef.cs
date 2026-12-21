using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public struct FPublicExportMap
{
    [FieldOffset(0x0)] public nint Allocation;
    [FieldOffset(0x0)] public long SingleItemKey;
    [FieldOffset(0x8)] public int Count;
    [FieldOffset(0xc)] public int SingleItemValue;
}

[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public struct FLoadedPackageRef
{
    [FieldOffset(0x0)] public nint Package;
    [FieldOffset(0x8)] public FPublicExportMap PublicExportMap;
    [FieldOffset(0x18)] public int RefCount;
    [FieldOffset(0x1c)] bool bAreAllPublicExportsLoaded;
    [FieldOffset(0x1d)] bool bIsMissing;
    [FieldOffset(0x1e)] bool bHasFailed;
    [FieldOffset(0x1f)] bool bHasBeenLoadedDebug;
}