// ReSharper disable InconsistentNaming
// ReSharper disable GrammarMistakeInComment

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

/**
 * Internal flags stored in the global object table, used by the garbage collector.
*/
[Flags]
public enum EInternalObjectFlags : uint
{
	None = 0,
	LoaderImport = 0x100000, // (1 << 20) Object is ready to be imported by another package during loading
	Garbage = 0x200000, // (1 << 21) Garbage from logical point of view and should not be referenced. This flag is mirrored in EObjectFlags as RF_Garbage for performance
    ReachableInCluster = 0x800000, // (1 << 23) External reference to object in cluster exists
	ClusterRoot = 0x1000000, // (1 << 24) Root of a cluster
	Native = 0x2000000, // (1 << 25) Native (UClass only). 
	Async = 0x4000000, // (1 << 26) Object exists only on a different thread than the game thread.
	AsyncLoading = 0x8000000, // (1 << 27) Object is being asynchronously loaded.
	Unreachable = 0x10000000, // (1 << 28) Object is not reachable on the object graph.
	PendingKill = 0x20000000, // (1 << 29) Objects that are pending destruction (invalid for gameplay but valid objects)
	RootSet = 0x40000000, // (1 << 30) Object will not be garbage collected, even if unreferenced.
	PendingConstruction = 0x80000000, // (1 << 31) Object didn't have its class constructor called yet (only the UObjectBase one to initialize its most basic members)
}