
using PdfSharp.Fonts;

namespace Claritycodex.Services
{
    public class WindowsFontResolver : IFontResolver
    {
        public string DefaultFontName => "Arial";

        public byte[]? GetFont(string faceName)
        {
            string fontPath = faceName switch
            {
                "Arial-Regular" => @"C:\Windows\Fonts\arial.ttf",
                "Arial-Bold" => @"C:\Windows\Fonts\arialbd.ttf",
                "Arial-Italic" => @"C:\Windows\Fonts\ariali.ttf",
                "Arial-BoldItalic" => @"C:\Windows\Fonts\arialbi.ttf",
                _ => throw new InvalidOperationException(
                    $"Unknown font: {faceName}")
            };

            return File.ReadAllBytes(fontPath);
        }

        public FontResolverInfo? ResolveTypeface(
            string familyName,
            bool isBold,
            bool isItalic)
        {
            if (!familyName.Equals(
                "Arial",
                StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string faceName = (isBold, isItalic) switch
            {
                (true, true) => "Arial-BoldItalic",
                (true, false) => "Arial-Bold",
                (false, true) => "Arial-Italic",
                _ => "Arial-Regular"
            };

            return new FontResolverInfo(faceName);
        }
    }
}