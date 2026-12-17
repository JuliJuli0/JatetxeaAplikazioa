using SQLite;

namespace JatetxeaAplikazioa.Modeloak;

/// <summary>
/// Errezeta taula. Osagaiak ez daude hemen, ErrezetaOsagaia taulan baizik.
/// </summary>
public class Errezeta
{
    /// <summary>Errezetaren Id-a (automatikoa).</summary>
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    /// <summary>Errezetaren izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>Sukaldaritza mota (Katalogoa.SukaldaritzaMotak).</summary>
    public string SukaldaritzaMota { get; set; } = "";

    /// <summary>Zailtasuna: Erraza, Ertaina edo Zaila.</summary>
    public string Zailtasuna { get; set; } = "";

    /// <summary>Prestaketa-denbora minututan.</summary>
    public int DenboraMin { get; set; }

    /// <summary>Balorazioa 0tik 10era.</summary>
    public double Balorazioa { get; set; }

    /// <summary>Prestatzeko pausoak.</summary>
    public string Argibideak { get; set; } = "";

    /// <summary>Errezeta egin duen sukaldariaren Id-a.</summary>
    [Indexed]
    public int SukaldariaId { get; set; }
}
