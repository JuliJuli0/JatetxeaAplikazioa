using SQLite;

namespace JatetxeaAplikazioa.Modeloak;

/// <summary>
/// Sukaldarien taula.
/// </summary>
public class Sukaldaria
{
    /// <summary>Sukaldariaren Id-a (automatikoa).</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>Abizenak.</summary>
    public string Abizenak { get; set; } = "";

    /// <summary>Jatorrizko herrialdea.</summary>
    public string Herrialdea { get; set; } = "";

    /// <summary>Espezialitatea.</summary>
    public string Espezialitatea { get; set; } = "";

    /// <summary>Izena eta abizenak batera. Ez da taulan gordetzen.</summary>
    [Ignore]
    public string IzenOsoa => (Izena + " " + Abizenak).Trim();
}
