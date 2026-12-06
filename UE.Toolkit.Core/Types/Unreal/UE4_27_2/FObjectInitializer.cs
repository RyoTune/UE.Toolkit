using System.Runtime.InteropServices;

namespace UE.Toolkit.Core.Types.Unreal.UE4_27_2;

[StructLayout(LayoutKind.Explicit, Size = 0x150)]
public unsafe struct FObjectInitializer
{
    [FieldOffset(0x0)] public UObjectBase* Obj;
    [FieldOffset(0x8)] public UObjectBase* ObjectArchetype;
    [FieldOffset(0x10)] public bool bCopyTransientsFromClassDefaults;
    [FieldOffset(0x11)] public bool bShouldInitializePropsFromArchetype;
    [FieldOffset(0x12)] public bool bSubobjectClassInitializationAllowed;
    [FieldOffset(0x18)] public nint InstanceGraph;
    [FieldOffset(0x140)] public UObjectBase* LastConstructedObject;
}