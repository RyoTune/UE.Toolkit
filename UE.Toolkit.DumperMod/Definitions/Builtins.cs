using System.Text;
using Reloaded.Mod.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UnrealEssentials.Interfaces;

namespace UE.Toolkit.DumperMod.Definitions;

public class Builtins(IUnrealEssentials essentials, IModConfig modConfig)
{
    private IUnrealEssentials Essentials = essentials;
    private IModConfig ModConfig = modConfig;

    private List<string> GetDefaultUsings()
    {
        List<string> Usings = [];
        if (Mod.Config.Schema == DumpSchema.Dynamic)
            Usings.Add("System.Runtime.CompilerServices");
        Usings.AddRange([
            "System.Runtime.InteropServices",
            "UE.Toolkit.Core.Types",
            "UE.Toolkit.Core.Types.Unreal.UE5_4_4",
        ]);
        if (Mod.Config.Schema == DumpSchema.Dynamic)
            Usings.AddRange([
                "UE.Toolkit.Core.Types.Unreal.Factories",
                "UE.Toolkit.Core.Types.Unreal.Factories.Interfaces",
                "UE.Toolkit.Core.Types.Unreal.Common.FunctionParam",
                "UE.Toolkit.Core.Types.Unreal.Common.GeneratedTypes",
            ]);
        var VerParts = Essentials.GetEngineVersion().Split("-")[^1].Split(".");
        // FText definition is different for versions below UE 5.4
        if (int.Parse(VerParts[0]) < 5 || int.Parse(VerParts[1]) < 4)
            Usings.Add("FText = UE.Toolkit.Core.Types.Unreal.UE4_27_2.FText");
        // Added FAnsiString and FUtf8String for UE 5.6+
        if (int.Parse(VerParts[0]) == 5 && int.Parse(VerParts[1]) >= 6)
        {
            Usings.Add("FAnsiString = UE.Toolkit.Core.Types.Unreal.UE5_6_1.FAnsiString");
            Usings.Add("FUtf8String = UE.Toolkit.Core.Types.Unreal.UE5_6_1.FUtf8String");
        }
        return Usings;
    }
    
    public void AddHeader(StringBuilder sb)
    {
        sb.AppendLine($"""
/* Generated with UE Toolkit: Dumper ({ModConfig.ModVersion})    */
/* GitHub: https://github.com/RyoTune/UE.Toolkit */
/* Author: RyoTune and Rirurin                   */
/* Special thanks to UE4SS team whose code was   */
/* used for reference.                           */

""");
        
        foreach (var use in GetDefaultUsings())
            sb.AppendLine($"using {use};");
            
        if (!string.IsNullOrEmpty(Mod.Config.FileUsings))
        {
            var usings = Mod.Config.FileUsings.Split(';',
                    StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Replace("using ", string.Empty));
            foreach (var use in usings) sb.AppendLine($"using {use};");
        }

        sb.AppendLine();
        if (Mod.Config.DisableXMLCommentWarning)
            sb.AppendLine("#pragma warning disable CS1591");
        sb.AppendLine("#nullable enable");

        sb.AppendLine();
        if (!string.IsNullOrEmpty(Mod.Config.FileNamespace))
        {
            sb.AppendLine($"namespace {Mod.Config.FileNamespace.TrimEnd(';').Replace("namespace ", string.Empty)};");
            sb.AppendLine();
        }
    }

    public void AddBaseObjectDefinition(StringBuilder sb)
    {
sb.AppendLine("""
public interface ITypeRepr<TRepr> where TRepr: unmanaged
{
    unsafe TRepr* Repr { get; }
}

public abstract class ObjectImpl(IUObject inner)
{
    public IUObject Inner { get; } = inner;
    
    protected Dictionary<string, int> CreateFieldOffsets()
    {
        Dictionary<string, int> Result = [];
        foreach (var Prop in Inner.ClassPrivate.PropertyLink)
            if (!Result.ContainsKey(Prop.NamePrivate))
                Result[Prop.NamePrivate] = Prop.Offset_Internal;
        return Result;
    }
    
    protected abstract int GetFieldOffset(string Name);
}

""");
    }
    
    public static string SanitizeName(string name)
    {
        // Denshattack: Dumper dies when calling string.Split on "?" name.  A valid FName and C# string was
        // constructed from the respective FNameEntry in GFNamePool so ????
        if (name == "?") return "Question"; // Rocky from Project Hail Mary
        
        var parts = name.Split('_');
        if (parts.Last().Length == 32 && parts.Length > 2)
        {
            name = string.Join(string.Empty, parts[..^2]);
            // SMT5V: Property that's a sequence of underscores becomes an empty string
            if (name == string.Empty) name = "EMPTY";
        }

        name = name.Replace('　', '_');
        name = name.Replace(' ', '_');
        name = name.Replace('-', '_');
        name = name.Replace('/', '_');
        name = name.Replace("?", string.Empty);
        name = name.Replace("&", string.Empty);
        name = name.Replace('(', '_');
        name = name.Replace(')', '_');
        name = name.Replace('[', '_');
        name = name.Replace(']', '_');
        name = name.Replace("+", "_");
        name = name.Replace("'", "_");
        name = name.Replace(":", "_");
        name = name.Replace(".", "_");
        name = name.Replace("%", "_");
        name = name.Replace("=", "_");
        //name = name.Replace('>', '_');
        // "lock" is a reserved keyword
        if (name == "lock") return "Lock";
        if (name == "object") name = "_object";
        if (name == "_") return "Underscore";

        // name = SanitizeForParam(name);
        
        if (char.IsDigit(name[0]))
        {
            name = '_' + name;
        }

        return name;
    }

    // Extra sanitization step to prevent C# treating a parameter named after a primitive data type as a data type
    public static string SanitizeForTypename(string name)
    {
        return name switch
        {
            "base" => "Base",
            "bool" => "Bool",
            "float" => "Float",
            "double" => "Double",
            "ref" => "Ref",
            "int" => "Int",
            "return" => "Return",
            "string" => "String",
            "Inner" => "Inner_",
            _ => name
        };
    }

    public static string SanitizeForFunctionName(string name)
    {
        name = name.Replace(".", "_");
        name = name.Replace(">", "_");
        name = name.Replace(":", "_");
        name = name.Replace("=", "_");
        return name;
    }
    
    public static string SanitizeForEnum(string name)
    {
        name = name.Replace(".", "_");
        return name;
    }
    
    // (Returns a reference type)
    public static bool IsNullableProperty(IFProperty prop)
        => prop.ClassPrivate.Name switch
        {
            "ClassProperty" or "ClassPtrProperty" or "ObjectProperty" => true,
            _ => false
        };
}