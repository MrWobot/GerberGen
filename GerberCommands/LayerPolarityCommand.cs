using Core.Threading;
using GerberGen.Interfaces;
using MathNet.Numerics.LinearAlgebra.Factorization;
using static ManagedCuda.NPP.NPPNativeMethods.NPPs;
using System.Reflection.Emit;
using GerberGen.Enums;

namespace GerberGen.GerberCommands
{
    /// <summary>
    /// Sets the layer polarity to dark else clear. 
    /// In Gerber terminology, dark means the aperture adds material — copper, solder mask cutout, etc. — wherever it draws.Clear would subtract/erase.This is almost always the starting state for a new layer.
    /// </summary>
    public class LayerPolarityCommand : IGerberCommand
    {
        public LayerPolarity LayerPolarity { get; }
        public LayerPolarityCommand(LayerPolarity layerPolarity)
        {
            LayerPolarity = layerPolarity;
        }
        public void Serialize(StringBuilder sb, FormatSpec fmt)
        {
            sb.AppendLine(LayerPolarity.GetGerberString());
        }
    }
}