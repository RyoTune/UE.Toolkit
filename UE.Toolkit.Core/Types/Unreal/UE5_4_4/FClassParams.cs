using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.UE4_27_2;

namespace UE.Toolkit.Core.Types.Unreal.UE5_4_4;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct FClassParams
{
    public nint ClassNoRegisterFunc; // UClass* (*ClassNoRegisterFunc)(); - StaticClass
    public nint ClassConfigNameUTF8;
    public FCppClassTypeInfoStatic* CppClassInfo;
    public nint DependencySingletonFuncs;
    public nint FunctionLinks;
    public FPropertyParamsBase** Properties;
    public nint ImplementedInterfaces;
    public uint _countPacked;
    public EClassFlags ClassFlags;

    public int NumDependencySingletons => (int)(_countPacked & 0xf);
    
    public int NumFunctions => (int)((_countPacked >> 4) & 0x7ff);
    
    public int NumProperties => (int)((_countPacked >> 15) & 0x7ff);
    
    public int NumImplementedInterfaces => (int)((_countPacked >> 26) & 0x3f);
    
    public FPropertyParamsBase* GetProperty(int Index)
    {
        if (Index < 0 || Index >= NumProperties) return null;
        return Properties[Index];
    }
}