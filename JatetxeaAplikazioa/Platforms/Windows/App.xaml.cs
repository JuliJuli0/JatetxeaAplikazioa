using Microsoft.UI.Xaml;

namespace JatetxeaAplikazioa.WinUI;

/// <summary>
/// Windows-eko abiarazte-klasea. MAUI aplikazioa sortzea besterik ez du egiten.
/// </summary>
public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// Eraikitzailea.
    /// </summary>
    public App()
    {
        this.InitializeComponent();
    }

    /// <summary>
    /// MauiProgram-i deitzen dio aplikazioa sortzeko.
    /// </summary>
    /// <returns>MAUI aplikazioa.</returns>
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
