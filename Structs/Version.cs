using GerberGen.Enums;
namespace GerberGen.Structs
{
    public struct GerberVersion
    {
        public int Major { get; }
        public int Minor { get; }

        public GerberVersion(int major, int minor)
        {
            if (major < 0) throw new ArgumentException($"{nameof(major)} must be >= 0");
            if (minor < 0) throw new ArgumentException($"{nameof(minor)} must be >= 0");
            Major = major;
            Minor = minor;
        }

        public override string ToString() => $"{Major}.{Minor}";
    }
}