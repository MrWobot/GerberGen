using GerberGen.Interfaces;

namespace GerberGen.GerberCommands
{
    public class EndOfFileCommand : IGerberCommand
    {
        public void Serialize(StringBuilder sb, FormatSpec fmt)
        {
            sb.AppendLine("M02*");
        }
    }
}