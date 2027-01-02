using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

namespace UE.Toolkit.Core.Types.Unreal.Common.GeneratedTypes;

public abstract class ObjectImpl(IUObject inner)
{
    public IUObject Inner { get; } = inner;
    
    protected Dictionary<string, int> CreateFieldOffsets()
    {
        Dictionary<string, int> Result = [];
        foreach (var Prop in Inner.ClassPrivate.PropertyLink)
            if (!Result.ContainsKey(Prop.NamePrivate))
                Result[Prop.NamePrivate] = Prop.Offset_Internal;
        return Result;
    }
    
    protected abstract int GetFieldOffset(string Name);
}