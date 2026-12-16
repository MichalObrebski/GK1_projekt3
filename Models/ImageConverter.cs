using System.Numerics;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GK_projekt3.Models;

/// <summary>
/// Konwertuje obraz między profilami i tworzy podgląd pikseli spoza gamutu.
/// </summary>
public static class ImageConverter
{
    private const int BytesPerPixel = 4;
    private static readonly Color OutOfGamutColor = Colors.Magenta;

    /// <summary>Zwraca nowy obraz zgodny z wybranym trybem podglądu.</summary>
    public static BitmapSource Convert(BitmapSource source, ProfileConverter converter, PreviewMode mode)
    {
        var bgra = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
        int width = bgra.PixelWidth;
        int height = bgra.PixelHeight;
        int stride = width * BytesPerPixel;

        var pixels = new byte[stride * height];
        bgra.CopyPixels(pixels, stride, 0);

        Parallel.For(0, height, y =>
        {
            var row = pixels.AsSpan(y * stride, stride);
            for (int i = 0; i < row.Length; i += BytesPerPixel)
                ConvertPixel(row.Slice(i, BytesPerPixel), converter, mode);
        });

        var result = BitmapSource.Create(width, height, source.DpiX, source.DpiY, PixelFormats.Bgra32, null, pixels, stride);
        result.Freeze();
        return result;
    }

    /// <summary>Zamienia piksel BGRA w miejscu; kanał alfa pozostaje bez zmian.</summary>
    private static void ConvertPixel(Span<byte> bgra, ProfileConverter converter, PreviewMode mode)
    {
        var rgb = new Vector3(bgra[2], bgra[1], bgra[0]) / 255f;
        var converted = converter.Convert(rgb, out bool isInGamut);

        if (mode == PreviewMode.OutOfGamut && !isInGamut)
        {
            bgra[0] = OutOfGamutColor.B;
            bgra[1] = OutOfGamutColor.G;
            bgra[2] = OutOfGamutColor.R;
            return;
        }

        var bytes = Vector3.Round(converted * 255f);
        bgra[0] = (byte)bytes.Z;
        bgra[1] = (byte)bytes.Y;
        bgra[2] = (byte)bytes.X;
    }
}
