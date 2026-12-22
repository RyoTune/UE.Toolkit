namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

public readonly struct FPackageIndex(int index) : IMapHashable, IEquatable<FPackageIndex>
{
    public int Index { get; } = index;

    public bool IsImport() => Index < 0;
    
    public bool IsExport() => Index > 0;

    public bool IsNull() => Index == 0;

    public uint GetTypeHash() => (uint)Index;

    public bool Equals(FPackageIndex other) => Index == other.Index;
}