namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

public readonly struct FPackageId(ulong id) : IMapHashable, IEquatable<FPackageId>
{
    public const ulong InvalidId = 0ul;
    
    public ulong Id { get; } = id;

    public bool IsValid() => Id != InvalidId;
    public uint GetTypeHash() => (uint)Id;

    public bool Equals(FPackageId other) => Id == other.Id;
}