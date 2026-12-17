namespace JatetxeaAplikazioa.Modeloak;

/// <summary>
/// Errezeta baten osagai bat pantailan erakusteko (ez da taula bat).
/// </summary>
public class OsagaiLerroa
{
    /// <summary>Osagaiaren Id-a.</summary>
    public int OsagaiaId { get; set; }

    /// <summary>Osagaiaren izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>Kantitatea.</summary>
    public double Kantitatea { get; set; }

    /// <summary>Unitatea.</summary>
    public string Unitatea { get; set; } = "";

    /// <summary>Kantitatea testu gisa, hamartar gehiegi gabe.</summary>
    public string KantitateTestua => Kantitatea.ToString("0.##");

    /// <summary>Kantitatea eta unitatea (adib. "400 g").</summary>
    public string Testua => KantitateTestua + " " + Unitatea;
}

/// <summary>
/// Errezeta pantailan erakusteko klasea: errezetaren datuak, sukaldariaren
/// izena eta osagaiak batera, XAML-ean Binding egiteko.
/// </summary>
public class ErrezetaIkuspegia
{
    /// <summary>Errezetaren Id-a.</summary>
    public int Id { get; set; }

    /// <summary>Errezetaren izena.</summary>
    public string Izena { get; set; } = "";

    /// <summary>Sukaldaritza mota.</summary>
    public string SukaldaritzaMota { get; set; } = "";

    /// <summary>Zailtasuna.</summary>
    public string Zailtasuna { get; set; } = "";

    /// <summary>Denbora minututan.</summary>
    public int DenboraMin { get; set; }

    /// <summary>Balorazioa (0-10).</summary>
    public double Balorazioa { get; set; }

    /// <summary>Prestatzeko pausoak.</summary>
    public string Argibideak { get; set; } = "";

    /// <summary>Sukaldariaren Id-a.</summary>
    public int SukaldariaId { get; set; }

    /// <summary>Sukaldariaren izen osoa.</summary>
    public string SukaldariIzena { get; set; } = "";

    /// <summary>Errezetaren osagaiak.</summary>
    public List<OsagaiLerroa> Osagaiak { get; set; } = new();

    /// <summary>Denbora testu gisa (adib. "45 min").</summary>
    public string DenboraTestua => DenboraMin + " min";

    /// <summary>Balorazioa izarrarekin.</summary>
    public string BalorazioTestua => $"★ {Balorazioa:0.0} / 10";

    /// <summary>Zerrendako bigarren lerroa: sukaldaria, denbora eta balorazioa.</summary>
    public string Azpititulua => $"{SukaldariIzena}  ·  {DenboraMin} min  ·  ★ {Balorazioa:0.0}";

    /// <summary>Argibideak dituen ala ez (ez badu, atala ezkutatzen da).</summary>
    public bool ArgibideakDitu => !string.IsNullOrWhiteSpace(Argibideak);
}
