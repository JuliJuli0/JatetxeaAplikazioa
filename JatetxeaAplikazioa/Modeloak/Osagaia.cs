using SQLite;

namespace JatetxeaAplikazioa.Modeloak;

/// <summary>
/// Osagaien taula. Izena ezin da errepikatu.
/// </summary>
public class Osagaia
{
    /// <summary>Osagaiaren Id-a (automatikoa).</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Osagaiaren izena.</summary>
    [Unique]
    public string Izena { get; set; } = "";
}
