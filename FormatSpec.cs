namespace GerberGen;

/// <summary>
/// Gerber format specification - coordinate format, units, scale.
/// Owns coordinate formatting for the entire file.
/// </summary>
public class FormatSpec
{
    private const double INCHES_PER_MM = 0.0393701;
    public int IntegerDigits { get; }
    public int DecimalDigits { get; }
    public bool MmElseInches { get; }

    private readonly long _scale;

    public FormatSpec(int integerDigits = 4, int decimalDigits = 6, bool mmElseInches = true)
    {
        IntegerDigits = integerDigits;
        DecimalDigits = decimalDigits;
        MmElseInches = mmElseInches;
        _scale = (long)Math.Pow(10, decimalDigits);
    }

    /// <summary>Format a mm value as a Gerber coordinate integer string for IntegerDigits and DecimalDigits </summary>
    public string FormatMmsCoordinateToGerberString(double value)
    {
        if (!MmElseInches) {
            value *= INCHES_PER_MM;
        }
        long val = (long)Math.Round(value * _scale);
        return val.ToString();
    }
    /// <summary>Format an inches value as a Gerber coordinate integer string for IntegerDigits and DecimalDigits </summary>
    public string FormatInchesCoordinateToGerberString(double value)
    {
        if (MmElseInches)
        {
            value /= INCHES_PER_MM;
        }
        long val = (long)Math.Round(value * _scale);
        return val.ToString();
    }

    public void Serialize(StringBuilder sb)
    {
        sb.AppendLine($"%FSLAX{IntegerDigits}{DecimalDigits}Y{IntegerDigits}{DecimalDigits}*%");
        sb.AppendLine(MmElseInches ? "%MOMM*%" : "%MOIN*%");
    }
}
