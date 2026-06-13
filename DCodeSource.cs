using Core.Collections;
using GerberGen.Enums;

namespace GerberGen
{
    public class DCodeSource
    {
        // Reserved D-codes per Gerber spec - never available for aperture assignment
        public const int DRAW = 1;
        public const int MOVE = 2;
        public const int FLASH = 3;
        // D04-D09 reserved for future use by spec
        public const int RESERVED_04 = 4;
        public const int RESERVED_05 = 5;
        public const int RESERVED_06 = 6;
        public const int RESERVED_07 = 7;
        public const int RESERVED_08 = 8;
        public const int RESERVED_09 = 9;
        private int _Next = 10;
        private DictionaryDictionary<ApertureShape, double, int> _MapApertureShapeToMapSingleSizeToDCode = new DictionaryDictionary<ApertureShape, double, int>();
        private DictionaryDictionaryDictionary<ApertureShape, double, double, int> _MapApertureShapeToMapSizeXToMapSizeYToDCode = new DictionaryDictionaryDictionary<ApertureShape, double, double, int>();
        public DCodeSource() { 
            
        }
        public int Next(ApertureShape apertureShape, double size)
        {
            switch (apertureShape)
            {
                case ApertureShape.Rectangle:
                case ApertureShape.Obround:
                    throw new ArgumentException(
                        $"{apertureShape} requires two sizes, use Next(ApertureShape, double, double)");
                case ApertureShape.Polygon:
                    throw new ArgumentException(
                        $"{apertureShape} requires specialist overload");
            }
            // Circle only reaches here
            if (_MapApertureShapeToMapSingleSizeToDCode.TryGetValue(
                apertureShape, size, out int dCode))
                return dCode;
            dCode = _Next++;
            _MapApertureShapeToMapSingleSizeToDCode.Map(apertureShape, size, dCode);
            return dCode;
        }

        public int Next(ApertureShape apertureShape, double sizeX, double sizeY)
        {
            switch (apertureShape)
            {
                case ApertureShape.Circle:
                    throw new ArgumentException(
                        $"{apertureShape} requires one size, use Next(ApertureShape, double)");
                case ApertureShape.Polygon:
                    throw new ArgumentException(
                        $"{apertureShape} requires specialist overload");
            }
            // Rectangle and Obround only reach here
            if (_MapApertureShapeToMapSizeXToMapSizeYToDCode.TryGetValue(
                apertureShape, sizeX, sizeY, out int dCode))
                return dCode;
            dCode = _Next++;
            _MapApertureShapeToMapSizeXToMapSizeYToDCode.Map(apertureShape, sizeX, sizeY, dCode);
            return dCode;
        }
    }

}