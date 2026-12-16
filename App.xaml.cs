using System.Windows;
using GK_projekt3.Services;
using GK_projekt3.ViewModels;
using GK_projekt3.Views;

namespace GK_projekt3;

/// <summary>
/// Punkt wejścia aplikacji: składa zależności i otwiera okno główne.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var viewModel = new MainViewModel(new ImageFileService());
        new MainWindow { DataContext = viewModel }.Show();
    }
}
