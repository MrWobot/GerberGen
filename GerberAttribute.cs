using GerberGen.Structs;

namespace GerberGen;

/// <summary>
/// Gerber X2 file attribute (TF. lines at the top of the file).
/// </summary>
public class GerberAttribute
{
    public string Name { get; }
    public string Value { get; }

    public GerberAttribute(string name, string value)
    {
        Name = name;
        Value = value;
    }

    // Convenience factories for common attributes
    public static GerberAttribute GenerationSoftware(string vendor, string tool, GerberVersion? version = null)
    {
        string value = version is null
            ? $"{vendor},{tool}"
            : $"{vendor},{tool},{version.Value.Major}.{version.Value.Minor}";
        return new("TF.GenerationSoftware", value);
    }

    public static GerberAttribute CreationDate(DateTime date)
        => new("TF.CreationDate", date.ToString("yyyy-MM-dd"));

    public static GerberAttribute FileFunction(FileFunction fileFunction)
        => new("TF.FileFunction", fileFunction.ToString());

    public static GerberAttribute FilePolarity(bool positive)
        => new("TF.FilePolarity", positive ? "Positive" : "Negative");

    public void Serialize(StringBuilder sb)
        => sb.AppendLine($"G04 #@! {Name},{Value}*");
}
