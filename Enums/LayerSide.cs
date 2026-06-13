namespace GerberGen.Enums
{
    public enum LayerSide
    {
        Top, Bottom, Inner, All
    }
    public static class LayerSideExtensions
    {
        public static string GetGerberString(this LayerSide layerSide) => layerSide switch
        {
            LayerSide.Top => "Top",
            LayerSide.Bottom => "Bottom",
            LayerSide.Inner => "Inner",
            LayerSide.All => "All",
            _ => throw new ArgumentOutOfRangeException(nameof(layerSide), $"Unknown {nameof(LayerSide)}: {layerSide}")
        };
    }
}
