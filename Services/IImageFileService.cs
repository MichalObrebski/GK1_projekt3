using System.Windows.Media.Imaging;

namespace GK_projekt3.Services;

/// <summary>
/// Wczytywanie i zapisywanie obrazów wybranych przez użytkownika.
/// </summary>
public interface IImageFileService
{
    /// <summary>Wczytuje obraz; null, gdy użytkownik anulował wybór.</summary>
    BitmapSource? Load();

    /// <summary>Zapisuje obraz w formacie wynikającym z rozszerzenia pliku.</summary>
    void Save(BitmapSource image);
}
