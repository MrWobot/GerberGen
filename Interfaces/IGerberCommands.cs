namespace GerberGen.Interfaces
{

    /// <summary>Base interface for all drawable/serialisable Gerber commands.</summary>
    public interface IGerberCommand
    {
        void Serialize(StringBuilder sb, FormatSpec fmt);
    }
}