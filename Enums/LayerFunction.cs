namespace GerberGen.Enums
{
    public enum LayerFunction
    {
        Copper,
        SolderMask,
        Silkscreen,
        Paste,
        Drill,
        Profile,        // board outline
        Drawing,        // mechanical/fabrication drawing
        OtherMisc      // catch-all for non-standard
    }
    public static class LayerFunctionExtensions
    {
        public static string GetGerberString(this LayerFunction function) => function switch
        {
            LayerFunction.Copper => "Copper",
            LayerFunction.SolderMask => "SolderMask",
            LayerFunction.Silkscreen => "Legend",        // official Gerber X2 term is Legend
            LayerFunction.Paste => "Paste",
            LayerFunction.Drill => "Drill",
            LayerFunction.Profile => "Profile",
            LayerFunction.Drawing => "OtherDrawing",
            LayerFunction.OtherMisc => "Other",
            _ => throw new ArgumentOutOfRangeException(nameof(function), $"Unknown {nameof(LayerFunction)}: {function}")
        };
    }
}
