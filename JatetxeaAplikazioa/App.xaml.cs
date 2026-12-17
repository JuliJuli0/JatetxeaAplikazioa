using JatetxeaAplikazioa.Zerbitzuak;

namespace JatetxeaAplikazioa;

/// <summary>
/// Aplikazioaren klase nagusia. Datu-basea hemen sortzen da orri guztientzat.
/// </summary>
public partial class App : Application
{
    /// <summary>Orri guztiek erabiltzen duten datu-basea.</summary>
    public static ErrezetaDatuBasea DatuBasea { get; private set; } = null!;

    // Orri batetik bestera pasatzean zein hautatu behar den gordetzeko
    public static int? ZainSukaldariaId { get; set; }
    public static int? ZainErrezetaId { get; set; }

    /// <summary>
    /// Eraikitzailea: gai argia jarri eta datu-basea sortzen du.
    /// </summary>
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light; // gai iluna ez dugu landu

        string bidea = Path.Combine(FileSystem.AppDataDirectory, "jatetxea.db3");
        DatuBasea = new ErrezetaDatuBasea(bidea);
    }

    /// <summary>
    /// Leiho nagusia sortzen du.
    /// </summary>
    /// <param name="activationState">Plataformaren egoera (ez da erabiltzen).</param>
    /// <returns>Aplikazioaren leihoa.</returns>
    protected override Window CreateWindow(IActivationState? activationState)
    {
        Window leihoa = new Window(new AppShell());
        leihoa.Title = "Errezeten Kudeaketa";
        leihoa.Width = 1200;
        leihoa.Height = 780;
        leihoa.MinimumWidth = 960;
        leihoa.MinimumHeight = 620;
        return leihoa;
    }
}
