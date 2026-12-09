using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Core.Types.Interfaces;

public class FieldClassGlobal(nint vtable, IFFieldClass param)
{
    public readonly nint Vtable = vtable;
    public readonly IFFieldClass Params = param;
}

public interface IUnrealClassesInternal
{
    public bool GetFieldClassGlobal(FName Name, out FieldClassGlobal FieldClass);
    
    public Delegate? GetToolkitBlueprintFunction(IUClass Class, string Name);
}

[Flags]
public enum StructType
{
    None = 0,
    Class = 1 << 0,
    ScriptStruct = 1 << 1
}