using System.IO;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace GK_projekt3.Services;

/// <summary>
/// Obsługa plików obrazów przez standardowe okna dialogowe Windows.
/// </summary>
public sealed class ImageFileService : IImageFileService
{
    private const string OpenFilter = "Obrazy|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff";
    private const string SaveFilter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";

    /// <summary>Wczytuje surowe wartości pikseli, ignorując profil ICC osadzony w pliku.</summary>
    public BitmapSource? Load()
    {
        var dialog = new OpenFileDialog { Filter = OpenFilter };
        if (dialog.ShowDialog() != true)
            return null;

        var image = new BitmapImage();
        image.BeginInit();
        image.UriSource = new Uri(dialog.FileName);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
        image.EndInit();
        image.Freeze();
        return image;
    }

    public void Save(BitmapSource image)
    {
        var dialog = new SaveFileDialog { Filter = SaveFilter, FileName = "wynik" };
        if (dialog.ShowDialog() != true)
            return;

        var encoder = CreateEncoder(Path.GetExtension(dialog.FileName));
        encoder.Frames.Add(BitmapFrame.Create(image));

        using var stream = File.Create(dialog.FileName);
        encoder.Save(stream);
    }

    private static BitmapEncoder CreateEncoder(string extension) => extension.ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => new JpegBitmapEncoder(),
        ".bmp" => new BmpBitmapEncoder(),
        _ => new PngBitmapEncoder(),
    };
}
