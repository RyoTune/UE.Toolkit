using UE.Toolkit.Core.Types.Unreal.UE5_4_4;

namespace UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;

public interface IUClass : IUStruct
{
    IUClass? GetSuperClass();

    IUFunction? GetFunction(string Name);

    IUFunction? GetFunction(string Name, bool bIsRecursive)
    {
        var currentClass = this;
        IUFunction? function = null;
        while (function == null && currentClass != null)
        {
            function = currentClass.GetFunction(Name);
            currentClass = currentClass.GetSuperClass();
            if (!bIsRecursive) break;
        }
        return function;
    }

    IEnumerable<IUFunction> GetFunctions();

    IEnumerable<IUFunction> GetFunctions(bool bIsRecursive)
    {
        var currentClass = this;
        List<IUFunction> functions = [];
        while (currentClass != null)
        {
            functions.AddRange(currentClass.GetFunctions());
            currentClass = currentClass.GetSuperClass();
            if (!bIsRecursive) break;
        }
        return functions;
    }

    IUObject? ClassDefaultObject { get; }

    nint Constructor { get; }

    EClassFlags ClassFlags { get; }
    
    EClassCastFlags ClassCastFlags { get; }
    
    nint FuncMap { get; }
}