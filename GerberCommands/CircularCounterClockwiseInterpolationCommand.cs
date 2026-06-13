using GerberGen.Interfaces;

namespace GerberGen.GerberCommands
{
    /// <summary>
    /// Sets the interpolation mode to linear — meaning subsequent draw commands move in straight lines between coordinates. The alternative modes are circular clockwise and circular counter-clockwise. Again, this is a safe default reset; you'd emit this before a straight-line segment if there's any chance the previous command left the plotter in arc mode.
    /// </summary>
    public class CircularCounterClockwiseInterpolationCommand : IGerberCommand
    {
        public void Serialize(StringBuilder sb, FormatSpec fmt)
        {
            sb.AppendLine("G03*");
        }
    }
}