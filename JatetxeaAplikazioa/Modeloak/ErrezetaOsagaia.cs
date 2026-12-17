using SQLite;

namespace JatetxeaAplikazioa.Modeloak;

/// <summary>
/// Errezeta eta osagaiaren arteko taula (N:M), kantitatearekin.
/// Osagai bat ezin da bi aldiz egon errezeta berean.
/// </summary>
public class ErrezetaOsagaia
{
    /// <summary>Lerroaren Id-a (automatikoa).</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Errezetaren Id-a.</summary>
    [Indexed("UX_ErrezetaOsagaia", 1, Unique = true)]
    public int ErrezetaId { get; set; }

    /// <summary>Osagaiaren Id-a.</summary>
    [Indexed("UX_ErrezetaOsagaia", 2, Unique = true)]
    public int OsagaiaId { get; set; }

    /// <summary>Zenbat behar den.</summary>
    public double Kantitatea { get; set; }

    /// <summary>Unitatea (g, kg, ml...).</summary>
    public string Unitatea { get; set; } = "";
}
