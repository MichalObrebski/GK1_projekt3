using GK_projekt3.Models;

namespace GK_projekt3.ViewModels;

/// <summary>
/// Edytowalny profil kolorów: wybór presetu i ręczna zmiana parametrów.
/// Jedynym źródłem stanu jest niezmienny <see cref="ColorProfile"/>, podmieniany przy każdej edycji.
/// </summary>
public sealed class ColorProfileViewModel(ColorProfile initial) : ViewModelBase
{
    private ColorProfile _profile = initial;

    public IReadOnlyList<ColorProfile> Presets => ColorProfilePresets.All;

    /// <summary>Aktualny profil złożony z wartości pól.</summary>
    public ColorProfile Profile
    {
        get => _profile;
        private set
        {
            _profile = value;
            OnPropertyChanged(string.Empty);
        }
    }

    /// <summary>Preset równy bieżącemu profilowi; null po ręcznej zmianie któregoś pola.</summary>
    public ColorProfile? SelectedPreset
    {
        get => Presets.FirstOrDefault(preset => preset == _profile);
        set
        {
            if (value is not null)
                Profile = value;
        }
    }

    #region Pola edycji

    public float Gamma
    {
        get => _profile.Gamma;
        set => Profile = _profile with { Gamma = value };
    }

    public float RedX
    {
        get => _profile.Red.X;
        set => Profile = _profile with { Red = _profile.Red with { X = value } };
    }

    public float RedY
    {
        get => _profile.Red.Y;
        set => Profile = _profile with { Red = _profile.Red with { Y = value } };
    }

    public float GreenX
    {
        get => _profile.Green.X;
        set => Profile = _profile with { Green = _profile.Green with { X = value } };
    }

    public float GreenY
    {
        get => _profile.Green.Y;
        set => Profile = _profile with { Green = _profile.Green with { Y = value } };
    }

    public float BlueX
    {
        get => _profile.Blue.X;
        set => Profile = _profile with { Blue = _profile.Blue with { X = value } };
    }

    public float BlueY
    {
        get => _profile.Blue.Y;
        set => Profile = _profile with { Blue = _profile.Blue with { Y = value } };
    }

    public float WhiteX
    {
        get => _profile.White.X;
        set => Profile = _profile with { White = _profile.White with { X = value } };
    }

    public float WhiteY
    {
        get => _profile.White.Y;
        set => Profile = _profile with { White = _profile.White with { Y = value } };
    }

    #endregion
}
