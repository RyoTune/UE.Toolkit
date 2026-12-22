using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Core.Types.Unreal.UE4_27_2;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct FClassParams
{
    public nint ClassNoRegisterFunc; // UClass* (*ClassNoRegisterFunc)(); - StaticClass
    public nint ClassConfigNameUTF8;
    public FCppClassTypeInfoStatic* CppClassInfo;
    public nint DependencySingletonFuncs; // nullptr? will already be initialized
    public nint FunctionLinks; // nullptr, initialize later
    public FPropertyParamsBase** Properties; // nullptr? may be able to initialize this later
    public nint ImplementedInterfaces; // nullptr
    public int NumDependencySingletons;
    public int NumFunctions;
    public int NumProperties;
    public int NumImplementedInterfaces;
    public EClassFlags ClassFlags;
    
    public FPropertyParamsBase* GetProperty(int Index)
    {
        if (Index < 0 || Index >= NumProperties) return null;
        return Properties[Index];
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct FCppClassTypeInfoStatic
{
    public bool bIsAbstract;
}