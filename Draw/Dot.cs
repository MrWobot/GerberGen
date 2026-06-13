using GerberGen;
using GerberGen.Enums;
using GerberGen.GerberCommands;

namespace GerberGen.GeometryGenerators
{
    public class Dot
    {
        public static void Draw(
            GerberFile file, double diameter)
        {
            file.SetCurrentArcMode(ArcMode.MultiQuadrant);
            file.SetCurrentLayerPolarity(LayerPolarity.Dark);
            file.SetCurrentInterpolationMode(InterpolationMode.Linear);
            ApertureDefinition apertureDefinition = ApertureDefinition.Circle(file.DCodeSource, diameter);
            file.AddAperture(apertureDefinition);
            file.AddCommand(new SelectApertureCommand(apertureDefinition));
            file.AddCommand(new FlashCommand(0, 0));
        }
    }

}