using PdfSharp.Fonts;

namespace ProjectGasStation.Reports
{
    public class WindowsFontResolver : IFontResolver
    {
        public string DefaultFontName => "Arial";

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            var fontName = string.IsNullOrWhiteSpace(familyName) ? DefaultFontName : familyName;
            return new FontResolverInfo($"{fontName}|b={isBold}|i={isItalic}");
        }

        public byte[]? GetFont(string faceName)
        {
            string fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            bool isBold = faceName.Contains("|b=True", StringComparison.OrdinalIgnoreCase);

            string fileName = isBold ? "arialbd.ttf" : "arial.ttf";
            string fullPath = Path.Combine(fontsDir, fileName);

            if (!File.Exists(fullPath))
                fullPath = Path.Combine(fontsDir, "arial.ttf");

            return File.Exists(fullPath) ? File.ReadAllBytes(fullPath) : null;
        }
    }
}