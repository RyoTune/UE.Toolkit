using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public struct FGuid
{
    [FieldOffset(0x0)] public int A; // Size: 0x4
    [FieldOffset(0x4)] public int B; // Size: 0x4
    [FieldOffset(0x8)] public int C; // Size: 0x4
    [FieldOffset(0xC)] public int D; // Size: 0x4

    public override string ToString() => $"{A:X} {B:X} {C:X} {D:X}";   
}