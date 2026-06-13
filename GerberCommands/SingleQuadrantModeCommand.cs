using GerberGen.Interfaces;

namespace GerberGen.GerberCommands
{
    /// <summary>
    /// Switches arc drawing to multi-quadrant mode. Gerber has two arc modes: single-quadrant (arcs ≤ 90°, simpler but limited) and multi-quadrant (arcs can span any angle, full circles included). Multi-quadrant is the safe default because it handles all arc geometries without the 90° restriction. Single-quadrant has a quirky sign convention that trips people up, so most toolchains just emit multi-quadrant unconditionally.
    /// </summary>
    public class SingleQuadrantModeCommand : IGerberCommand
    {
        public void Serialize(StringBuilder sb, FormatSpec fmt)
        {
            sb.AppendLine("G74*");
        }
    }
}