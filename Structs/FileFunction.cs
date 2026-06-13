using GerberGen.Enums;
namespace GerberGen.Structs
{
    public sealed class FileFunction
    {
        public LayerFunction LayerFunction { get; }
        public int? LayerNumber { get; }
        public LayerSide? LayerSide { get; }

        private FileFunction(LayerFunction layerFunction, int? layerNumber = null, LayerSide? layerSide = null)
        {
            LayerFunction = layerFunction;
            LayerNumber = layerNumber;
            LayerSide = layerSide;
        }

        // Copper — LayerNumber and LayerSide both mandatory
        public static FileFunction Copper(int layerNumber, LayerSide layerSide)
        {
            if (layerNumber < 1)
                throw new ArgumentException($"{nameof(layerNumber)} must be greater than zero");
            return new FileFunction(LayerFunction.Copper, layerNumber, layerSide);
        }

        // SolderMask — LayerSide mandatory, no LayerNumber
        public static FileFunction SolderMask(LayerSide layerSide)
            => new(LayerFunction.SolderMask, layerSide: layerSide);

        // Silkscreen — LayerSide mandatory, no LayerNumber
        public static FileFunction Silkscreen(LayerSide layerSide)
            => new(LayerFunction.Silkscreen, layerSide: layerSide);

        // Paste — LayerSide mandatory, no LayerNumber
        public static FileFunction Paste(LayerSide layerSide)
            => new(LayerFunction.Paste, layerSide: layerSide);

        // Drill — both optional
        public static FileFunction Drill(LayerSide? layerSide = null)
            => new(LayerFunction.Drill, layerSide: layerSide);

        // Profile — no LayerNumber, no LayerSide
        public static FileFunction Profile()
            => new(LayerFunction.Profile);

        // Drawing — no LayerNumber, no LayerSide
        public static FileFunction Drawing()
            => new(LayerFunction.Drawing);

        // OtherMisc — both optional
        public static FileFunction OtherMisc(LayerSide? layerSide = null)
            => new(LayerFunction.OtherMisc, layerSide: layerSide); 
        public override string ToString()
        {
            switch (LayerFunction)
            {
                case LayerFunction.Copper:
                    return $"{LayerFunction.GetGerberString()},L{LayerNumber},{LayerSide!.Value.GetGerberString()}";

                case LayerFunction.SolderMask:
                case LayerFunction.Silkscreen:
                case LayerFunction.Paste:
                    return $"{LayerFunction.GetGerberString()},{LayerSide!.Value.GetGerberString()}";

                case LayerFunction.Drill:
                case LayerFunction.OtherMisc:
                    if (LayerSide.HasValue)
                        return $"{LayerFunction.GetGerberString()},{LayerSide.Value.GetGerberString()}";
                    else
                        return LayerFunction.GetGerberString();

                case LayerFunction.Profile:
                case LayerFunction.Drawing:
                    return LayerFunction.GetGerberString();

                default:
                    throw new InvalidOperationException($"Unknown {nameof(LayerFunction)}: {LayerFunction}");
            }
        }
    }
}