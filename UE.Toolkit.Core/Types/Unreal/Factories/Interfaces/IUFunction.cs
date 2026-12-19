using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

public interface IUFunction : IUStruct
{
    EFunctionFlags FunctionFlags { get; set; }
    int ParamCount { get; set; }
    int ParamSize { get; set; }
    int ReturnValueOffset { get; set; }

    int GetTotalParameterSize();
    
    nint FunctionPtr { get; set; }

    bool HasReturnValue() => ReturnValueOffset != 0xffff;

    bool IsStatic() => FunctionFlags.HasFlag(EFunctionFlags.FUNC_Static);
}