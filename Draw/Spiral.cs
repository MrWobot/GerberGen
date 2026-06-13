using GerberGen;
using GerberGen.Enums;
using GerberGen.GerberCommands;

namespace GerberGen.Draw
{
    public class Spiral
    {

        /// <summary>
        /// Generates an Archimedean spiral as a list of commands.
        /// </summary>
        public static void Draw(
            GerberFile file,
            double trackWidth,
            double innerRadiusMm = 1.0,
            double outerRadiusMm = 5.0,
            int turns = 5,
            int segmentsPerTurn = 200,
            double offsetX = 0.0,
            double offsetY = 0.0,
            double startAngleRadians = 0.0)
        {
            file.SetCurrentArcMode(ArcMode.MultiQuadrant);
            file.SetCurrentLayerPolarity(LayerPolarity.Dark);
            file.SetCurrentInterpolationMode(InterpolationMode.Linear);
            var spiralApertureDefinition = 
                ApertureDefinition.Circle(file.DCodeSource, trackWidth);
            file.AddAperture(spiralApertureDefinition);
            file.AddCommand(new SelectApertureCommand(spiralApertureDefinition));
            int totalSegments = turns * segmentsPerTurn;
            double maxAngle = turns * 2.0 * Math.PI;

            // Move to start - no draw
            (double sx, double sy) = PointAt(0, totalSegments, maxAngle,
                    innerRadiusMm, outerRadiusMm, startAngleRadians);

            file.AddCommand(new MoveCommand(sx + offsetX, sy + offsetY));

            // Draw all segments
            for (int i = 1; i <= totalSegments; i++)
            {
                (double x, double y) = PointAt(i, totalSegments, maxAngle,
                    innerRadiusMm, outerRadiusMm, startAngleRadians);
                file.AddCommand(new DrawCommand(x + offsetX, y + offsetY));
            }
        }

        private static (double x, double y) PointAt(int i, int totalSegments, double maxAngle,
            double  innerRadiusMm, double outerRadiusMm,
            double startAngleRadians)
        {
            double t = (double)i / totalSegments;
            double angle = startAngleRadians + t * maxAngle;
            double r = innerRadiusMm + (outerRadiusMm - innerRadiusMm) * t;
            return (r * Math.Cos(angle), r * Math.Sin(angle));
        }
    }

}