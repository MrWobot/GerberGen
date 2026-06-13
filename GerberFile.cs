using GerberGen.Enums;
using GerberGen.GerberCommands;
using GerberGen.Interfaces;
using GerberGen.Structs;
using System.Drawing.Drawing2D;
using InterpolationMode = GerberGen.Enums.InterpolationMode;
namespace GerberGen
{

    /// <summary>
    /// Root of the Gerber file hierarchy.
    /// Owns all child elements and serialises the complete file via ToString().
    /// </summary>
    public class GerberFile
    {
        private DCodeSource _CodeSource = new DCodeSource();
        public DCodeSource DCodeSource { get { return _CodeSource; } }
        public string? Description { get; } = string.Empty;
        public FormatSpec Format { get; }
        public FileFunction FileFunction { get; }

        private readonly List<GerberAttribute> _Attributes = new();
        private readonly List<ApertureDefinition> _Apertures = new();
        private readonly List<IGerberCommand> _Commands = new();
        private ArcMode? _CurrentArcMode = null;
        private LayerPolarity? _CurrentLayerPolarity = null;
        private InterpolationMode? _CurrentInterpolationMode = null;
        public GerberFile(
            FormatSpec format,
            FileFunction fileFunction,
            string vendor,
            string tool,
            GerberVersion? version = null,
            DateTime? creationDate = null,
            string? description = null,
            bool polarityIsPositive = true
        )
        {
            Format = format;
            Description = description;
            FileFunction = fileFunction;
            AddAttribute(GerberAttribute.GenerationSoftware(vendor, tool, version));
            AddAttribute(GerberAttribute.CreationDate(creationDate ?? DateTime.Today));
            AddAttribute(GerberAttribute.FileFunction(fileFunction));
            AddAttribute(GerberAttribute.FilePolarity(positive: polarityIsPositive));
        }
        public void SetCurrentArcMode(ArcMode arcMode) {
            if (_CurrentArcMode!=null&&arcMode == _CurrentArcMode.Value) return;
            _CurrentArcMode = arcMode;
            switch (arcMode)
            {
                case ArcMode.MultiQuadrant:
                    AddCommand(new MultiQuadrantModeCommand());
                    break;
                case ArcMode.SingleQuadrant:
                    AddCommand(new SingleQuadrantModeCommand());
                    break;
                default:
                    throw new NotImplementedException($"Not implemented for {nameof(ArcMode)}.{Enum.GetName(typeof(ArcMode), arcMode)}");
            }
        }
        public void SetCurrentLayerPolarity(LayerPolarity layerPolarity)
        {
            if (_CurrentLayerPolarity != null && layerPolarity == _CurrentLayerPolarity.Value) return;
            _CurrentLayerPolarity = layerPolarity;
            AddCommand(new LayerPolarityCommand(layerPolarity));
        }
        public void SetCurrentInterpolationMode(InterpolationMode interpolationMode)
        {
            if (_CurrentInterpolationMode != null && interpolationMode == _CurrentInterpolationMode.Value) return;
            _CurrentInterpolationMode = interpolationMode;
            switch (interpolationMode)
            {
                case InterpolationMode.Linear:
                    AddCommand(new LinearInterpolationCommand());
                    break;
                case InterpolationMode.CircularClockwise:
                    AddCommand(new CircularClockwiseInterpolationCommand());
                    break;
                case InterpolationMode.CircularCounterClockwise:
                    AddCommand(new CircularCounterClockwiseInterpolationCommand());
                    break;
                default:
                    throw new NotImplementedException(
                        $"Not implemented for {nameof(InterpolationMode)}.{Enum.GetName(typeof(InterpolationMode), interpolationMode)}");
            }
        }

        public void AddAttribute(GerberAttribute attr)
        {
            _Attributes.Add(attr);
        }
        public void AddAperture(ApertureDefinition apt)
        {
            _Apertures.Add(apt);
        }
        public void AddCommand(IGerberCommand cmd)
        {
            _Commands.Add(cmd);
        }

        /// <summary>
        /// Serialise the complete Gerber file to a string.
        /// Order: X2 attributes → format → layer polarity → apertures → commands → EOF
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();

            // X2 attributes first
            foreach (var attr in _Attributes)
                attr.Serialize(sb);

            // Optional description comment
            if (!string.IsNullOrWhiteSpace(Description))
                sb.AppendLine($"G04 {Description}*");

            // Format spec (FSLA + units)
            Format.Serialize(sb);

            // Aperture definitions
            foreach (var apt in _Apertures)
                apt.Serialize(sb);

            // Commands (mode setup, draws, flashes, EOF)
            foreach (var cmd in _Commands)
                cmd.Serialize(sb, Format);

            return sb.ToString();
        }

        public void SaveTo(string path)
        {
            File.WriteAllText(path, ToString());
        }
        public void SaveToDirectory(string directoryPath) {
            File.WriteAllText(Path.Combine(directoryPath, GetAppropriateFileName()), ToString());
        }
        private string GetAppropriateFileName()
        {
            var side = FileFunction.LayerSide;
            switch (FileFunction.LayerFunction)
            {
                case LayerFunction.Copper:
                    return side switch
                    {
                        LayerSide.Top => "F_Cu.gbr",
                        LayerSide.Bottom => "B_Cu.gbr",
                        LayerSide.Inner => $"In{FileFunction.LayerNumber}_Cu.gbr",
                        _ => $"Cu_L{FileFunction.LayerNumber}.gbr"
                    };
                case LayerFunction.SolderMask:
                    return side switch
                    {
                        LayerSide.Top => "F_Mask.gbr",
                        LayerSide.Bottom => "B_Mask.gbr",
                        _ => "Mask.gbr"
                    };
                case LayerFunction.Silkscreen:
                    return side switch
                    {
                        LayerSide.Top => "F_Silkscreen.gbr",
                        LayerSide.Bottom => "B_Silkscreen.gbr",
                        _ => "Silkscreen.gbr"
                    };
                case LayerFunction.Paste:
                    return side switch
                    {
                        LayerSide.Top => "F_Paste.gbr",
                        LayerSide.Bottom => "B_Paste.gbr",
                        _ => "Paste.gbr"
                    };
                case LayerFunction.Drill:
                    return "PTH.drl";
                case LayerFunction.Profile:
                    return "Edge_Cuts.gbr";
                case LayerFunction.Drawing:
                    return "Dwgs_User.gbr";
                case LayerFunction.OtherMisc:
                    return "Misc.gbr";
                default:
                    throw new NotImplementedException(
                        $"No filename mapping for {nameof(LayerFunction)}.{Enum.GetName(typeof(LayerFunction), FileFunction.LayerFunction)}");
            }
        }
    }

}