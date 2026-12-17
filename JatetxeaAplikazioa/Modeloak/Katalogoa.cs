namespace JatetxeaAplikazioa.Modeloak;

/// <summary>
/// Aplikazioan erabiltzen diren zerrendak eta balio finkoak.
/// </summary>
public static class Katalogoa
{
    /// <summary>Denbora txikiena (minutu).</summary>
    public const int DenboraMin = 1;

    /// <summary>Denbora handiena (minutu).</summary>
    public const int DenboraMax = 600;

    /// <summary>Slider-aren pauso bakoitza zenbat minutu den (20 x 30 = 600).</summary>
    public const int DenboraPausoa = 30;

    // Bilaketa-irizpideak
    public const string IrizpideDenak = "Denak";
    public const string IrizpideIzena = "Izena";
    public const string IrizpideSukaldaria = "Sukaldaria";
    public const string IrizpideOsagaia = "Osagaia";
    public const string IrizpideMota = "Sukaldaritza mota";

    /// <summary>Bilaketa-irizpideen zerrenda.</summary>
    public static string[] BilaketaIrizpideak = { IrizpideDenak, IrizpideIzena, IrizpideSukaldaria, IrizpideOsagaia, IrizpideMota };

    /// <summary>Zailtasun-mailak.</summary>
    public static string[] Zailtasunak = { "Erraza", "Ertaina", "Zaila" };

    /// <summary>Sukaldaritza motak.</summary>
    public static string[] SukaldaritzaMotak =
    {
        "Euskal sukaldaritza", "Espainiarra", "Italiarra", "Frantsesa",
        "Mediterraneoa", "Japoniarra", "Mexikarra", "Indiarra"
    };

    /// <summary>Osagaien unitateak.</summary>
    public static string[] Unitateak = { "g", "kg", "ml", "l", "koilarakada", "koilarakada txikia", "pitin bat", "ale" };
}
