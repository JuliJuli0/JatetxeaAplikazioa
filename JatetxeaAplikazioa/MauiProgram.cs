namespace JatetxeaAplikazioa;

/// <summary>
/// MAUI aplikazioa konfiguratzen duen klasea.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// Aplikazioa sortzen du.
    /// </summary>
    /// <returns>Konfiguratutako aplikazioa.</returns>
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        return builder.Build();
    }
}
