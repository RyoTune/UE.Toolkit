using System.Runtime.InteropServices;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Core.Types.Unreal.UE4_27_2;
using UE.Toolkit.Core.Types.Unreal.UE5_4_4;
using UE.Toolkit.Interfaces;

namespace UE.Toolkit.Reloaded.Reflection;

public abstract class BaseTypeFactory(IUnrealFactory factory, IUnrealMemory memory, 
    IUnrealClasses classes, IPropertyFlagsBuilder flags)
{
    
    // public abstract void CreateScriptStruct(string Name, int Size);
    public abstract bool CreateI8Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateI16Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateI32Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateI64Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateU8Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateU16Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateU32Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateU64Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateF32Param(string Name, int Offset, out IFGenericPropertyParams? Out);
    public abstract bool CreateF64Param(string Name, int Offset, out IFGenericPropertyParams? Out);

    internal abstract bool CreateStructParam(string Name, int Size,
        List<IFPropertyParams> Fields, out IFStructParams? Out);

    internal bool CreateStructParam(string Name, int Size, out IFStructParams? Out)
        => CreateStructParam(Name, Size, [], out Out);

    internal abstract bool CreateClassParam(string Name, int Size, out IFClassParams? Out);
    
    
    #region Dependencies
    
    protected readonly IUnrealFactory Factory = factory;
    protected readonly IUnrealMemory Memory = memory;
    protected readonly IUnrealClasses Classes = classes;
    protected readonly IPropertyFlagsBuilder Flags = flags;
    
    #endregion
    
    #region Constants

    protected const int TYPE_ALIGNMENT = 0x10;
    protected const uint CPP_STRUCT_OPS_ALIGNMENT = 0x8;

    #endregion
}

public abstract class TypeFactoryDefault(
    IUnrealFactory factory,
    IUnrealMemory memory,
    IUnrealClasses classes,
    IPropertyFlagsBuilder flags)
    : BaseTypeFactory(factory, memory, classes, flags)
{
    
    protected static Func<nint, int, nint>? FMemory_Malloc_Static = null;
    
    protected static nint CurrentCppStructOpsVtable;
    protected static uint CurrentCppStructOpsSize;
    
    protected unsafe FCppClassTypeInfoStatic* CppClassInfoDefault;

    protected unsafe void GetOrCreateCppClassInfoDefault()
    {
        if (CppClassInfoDefault == null)
        {
            CppClassInfoDefault = (FCppClassTypeInfoStatic*)Marshal.AllocHGlobal(sizeof(FCppClassTypeInfoStatic));
            CppClassInfoDefault->bIsAbstract = false;
        }  
    }

    protected abstract bool CreateGenericParam(string Name, int Offset,
        EPropertyGenFlags GenFlags, out IFGenericPropertyParams? Out);
    
    public override bool CreateI8Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Int8, out Out);
    
    public override bool CreateI16Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Int16, out Out);
    
    public override bool CreateI32Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Int, out Out);
    
    public override bool CreateI64Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Int64, out Out);
    
    public override bool CreateU8Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Int8, out Out);
    
    public override bool CreateU16Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.UInt16, out Out);
    
    public override bool CreateU32Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.UInt32, out Out);
    
    public override bool CreateU64Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.UInt64, out Out);
    
    public override bool CreateF32Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Float, out Out);
    
    public override bool CreateF64Param(string Name, int Offset, out IFGenericPropertyParams? Out)
        => CreateGenericParam(Name, Offset, EPropertyGenFlags.Double, out Out);

    protected abstract int GetCppStructOpsVtableSize();
}