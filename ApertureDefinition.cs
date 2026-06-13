using GerberGen.Enums;

namespace GerberGen
{

    /// <summary>
    /// A single aperture definition (ADD command).
    /// D-codes start at 10 per Gerber spec.
    /// </summary>
    public class ApertureDefinition
    {
        public int DCode { get; }
        public ApertureShape Shape { get; }
        public double SizeX { get; }
        public double SizeY { get; }  // Only used for Rectangle/Obround

        protected ApertureDefinition(DCodeSource dCodeSource, ApertureShape shape, double sizeX, double sizeY)
        {
            DCode = dCodeSource.Next(shape, sizeX, sizeY);
            Shape = shape;
            SizeX = sizeX;
            SizeY = sizeY;
        }
        protected ApertureDefinition(DCodeSource dCodeSource, ApertureShape shape, double size)
        {
            DCode = dCodeSource.Next(shape, size);
            Shape = shape;
            SizeX = size;
        }
        public static ApertureDefinition Circle(DCodeSource dCodeSource, double size)
        {
            return new ApertureDefinition(dCodeSource, ApertureShape.Circle, size);
        }
        public static ApertureDefinition Rectangle(DCodeSource dCodeSource, double sizeX, double sizeY)
        {
            return new ApertureDefinition(dCodeSource, ApertureShape.Rectangle, sizeX, sizeY);
        }
        public static ApertureDefinition Obround(DCodeSource dCodeSource, double sizeX, double sizeY)
        {
            return new ApertureDefinition(dCodeSource, ApertureShape.Obround, sizeX, sizeY);
        }

        public void Serialize(StringBuilder sb)
        {
            string shapeCode = Shape switch
            {
                ApertureShape.Circle => "C",
                ApertureShape.Rectangle => "R",
                ApertureShape.Obround => "O",
                ApertureShape.Polygon => "P",
                _ => throw new InvalidOperationException($"Unknown shape: {Shape}")
            };
            sb.AppendLine($"%ADD{DCode}{shapeCode},{GetSizeString()}*%");
        }
        private string GetSizeString() {
            switch (Shape) {
                case ApertureShape.Circle:
                    return SizeX.ToString();
                case ApertureShape.Rectangle:
                case ApertureShape.Obround:
                    return $"{SizeX}X{SizeY}";
                default:
                    throw new NotImplementedException($"Not implemented for {nameof(ApertureShape)}.{Enum.GetName(typeof(ApertureShape), Shape)}");
            }
        }
    }
}