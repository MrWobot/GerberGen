namespace GerberGen.Enums
{
    public enum LayerPolarity { Dark/*Add material*/, Clear/*Subtract material*/}
    public static class LayerPolarityExtensions
    {
        public static string GetGerberString(this LayerPolarity layerPolarity)
        {
            switch (layerPolarity)
            {
                case LayerPolarity.Dark:
                    return "%LPD*%";
                case LayerPolarity.Clear:
                    return "%LPC*%";
                default:
                    throw new NotImplementedException($"{nameof(layerPolarity)}.{Enum.GetName(typeof(LayerPolarity), layerPolarity)}");
            }
        }
    }
}