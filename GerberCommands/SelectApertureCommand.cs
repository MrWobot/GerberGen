using GerberGen.Interfaces;

namespace GerberGen.GerberCommands
{
    public class SelectApertureCommand : IGerberCommand
    {
        public ApertureDefinition ApertureDefinition { get;}
        public SelectApertureCommand(ApertureDefinition apertureDefinition) {
            ApertureDefinition = apertureDefinition;
        }
        public void Serialize(StringBuilder sb, FormatSpec fmt)
        {
            sb.AppendLine($"D{ApertureDefinition.DCode}*");
        }
    }
}