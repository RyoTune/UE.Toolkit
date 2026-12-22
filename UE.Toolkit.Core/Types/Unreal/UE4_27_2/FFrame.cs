using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE4_27_2;

[StructLayout(LayoutKind.Explicit, Size = 0x98)]
public unsafe struct FFrame
{
    [FieldOffset(0x10)] public UFunction* Node;
    [FieldOffset(0x18)] public UObjectBase* Object;
    [FieldOffset(0x20)] public nint Code;
    [FieldOffset(0x28)] public nint Locals;
    [FieldOffset(0x30)] public FProperty* MostRecentProperty;
    [FieldOffset(0x38)] public nint MostRecentPropertyAddress;
    [FieldOffset(0x70)] public FFrame* PreviousFrame;
    [FieldOffset(0x78)] public nint OutParms;
    [FieldOffset(0x80)] public FField* PropertyChainForCompiledIn;
    [FieldOffset(0x88)] public UFunction* CurrentNativeFunction;
    [FieldOffset(0x90)] public bool bArrayContextFailed;
}