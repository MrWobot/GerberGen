using GerberGen.Interfaces;

namespace GerberGen.GerberCommands
{

    public class DrawCommand : IGerberCommand
    {
        public double X { get; }
        public double Y { get; }
        public DrawCommand(double x, double y) { X = x; Y = y; }
        public void Serialize(StringBuilder sb, FormatSpec fmt)
        {
            sb.AppendLine($"X{fmt.FormatMmsCoordinateToGerberString(X)}Y{fmt.FormatMmsCoordinateToGerberString(Y)}D01*");
        }
    }
}