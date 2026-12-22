using HashifyNet;
using HashifyNet.Algorithms.CityHash;

namespace UE.Toolkit.Reloaded.Common;

public static class HashAlgorithms
{
    public static ICityHash CityHash32 = HashFactory<ICityHash>.Create();
    public static ICityHash CityHash64 = HashFactory<ICityHash>.Create(new CityHashConfigProfile64Bits());
}