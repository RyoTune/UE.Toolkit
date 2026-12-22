namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

public enum EPackageObjectType
{
    Export,
    ScriptImport,
    PackageImport,
    Null,
}

public readonly struct FPackageObjectIndex(EPackageObjectType type, ulong id) : IMapHashable, IEquatable<FPackageObjectIndex>
{
    public readonly ulong TypeAndId = ((ulong)type << (int)TypeShift) | id;

    public const ulong IndexBits = 62ul;
    public const ulong IndexMask = (1ul << (int)IndexBits) - 1ul;
    public const ulong TypeMask = ~IndexMask;
    public const ulong TypeShift = IndexBits;
    public const ulong Invalid = ~0ul;
    
    public uint GetTypeHash() => (uint)TypeAndId;

    public bool IsNull() => TypeAndId == Invalid;

    public bool IsExport() => (EPackageObjectType)(TypeAndId >> (int)TypeShift) == EPackageObjectType.Export;

    public bool IsImport() => IsScriptImport() || IsPackageImport();
    
    public bool IsScriptImport() => (EPackageObjectType)(TypeAndId >> (int)TypeShift) == EPackageObjectType.ScriptImport;
    
    public bool IsPackageImport() => (EPackageObjectType)(TypeAndId >> (int)TypeShift) == EPackageObjectType.PackageImport;

    public ulong Value => TypeAndId & IndexMask;

    public static FPackageObjectIndex FromExportIndex(int Index)
        => new(EPackageObjectType.Export, (ulong)Index);
    
    public static FPackageObjectIndex FromScriptImport(ulong Hash)
        => new(EPackageObjectType.ScriptImport, Hash);
    
    public static FPackageObjectIndex FromPackageImport(ulong Hash)
        => new(EPackageObjectType.PackageImport, Hash);

    public bool Equals(FPackageObjectIndex other) => TypeAndId == other.TypeAndId;

    public override string ToString()
        => $"FPackageObjectIndex(index = 0x{Value:x}, type = {(EPackageObjectType)((TypeAndId & TypeMask) >> (int)TypeShift)})";
}