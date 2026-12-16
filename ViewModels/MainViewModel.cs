using System.Windows.Input;
using System.Windows.Media.Imaging;
using GK_projekt3.Models;
using GK_projekt3.Services;

namespace GK_projekt3.ViewModels;

/// <summary>
/// Stan okna głównego: profile, obraz źródłowy i wynikowy oraz komendy menu.
/// </summary>
public sealed class MainViewModel : ViewModelBase
{
    private readonly IImageFileService _files;
    private BitmapSource? _sourceImage;
    private BitmapSource? _resultImage;
    private bool _highlightOutOfGamut;

    public MainViewModel(IImageFileService files)
    {
        _files = files;
        LoadCommand = new RelayCommand(Load);
        GenerateCommand = new RelayCommand(Generate, () => SourceImage is not null);
        SaveCommand = new RelayCommand(Save, () => ResultImage is not null);
    }

    public ColorProfileViewModel SourceProfile { get; } = new(ColorProfilePresets.SRgb);
    public ColorProfileViewModel TargetProfile { get; } = new(ColorProfilePresets.WideGamut);

    /// <summary>Wczytany obraz, wyświetlany bez żadnej konwersji.</summary>
    public BitmapSource? SourceImage
    {
        get => _sourceImage;
        private set => SetProperty(ref _sourceImage, value);
    }

    /// <summary>Obraz po konwersji między profilami.</summary>
    public BitmapSource? ResultImage
    {
        get => _resultImage;
        private set => SetProperty(ref _resultImage, value);
    }

    /// <summary>Przełącza wynik między kolorem przybliżonym a wyróżnieniem pikseli spoza gamutu.</summary>
    public bool HighlightOutOfGamut
    {
        get => _highlightOutOfGamut;
        set
        {
            if (SetProperty(ref _highlightOutOfGamut, value) && ResultImage is not null)
                Generate();
        }
    }

    public ICommand LoadCommand { get; }
    public ICommand GenerateCommand { get; }
    public ICommand SaveCommand { get; }

    #region Komendy

    private void Load()
    {
        var image = _files.Load();
        if (image is null)
            return;

        SourceImage = image;
        ResultImage = null;
    }

    private void Generate()
    {
        var converter = new ProfileConverter(SourceProfile.Profile, TargetProfile.Profile);
        var mode = HighlightOutOfGamut ? PreviewMode.OutOfGamut : PreviewMode.Converted;

        ResultImage = ImageConverter.Convert(SourceImage!, converter, mode);
    }

    private void Save() => _files.Save(ResultImage!);

    #endregion
}
