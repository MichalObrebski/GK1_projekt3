using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GK_projekt3.ViewModels;

/// <summary>
/// Bazowa klasa ViewModeli z powiadamianiem o zmianie właściwości.
/// </summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>Ustawia pole i powiadamia o zmianie, jeśli wartość jest inna.</summary>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
