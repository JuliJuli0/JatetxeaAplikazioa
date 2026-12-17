using JatetxeaAplikazioa.Modeloak;
using SQLite;

namespace JatetxeaAplikazioa.Zerbitzuak;

/// <summary>
/// SQLite datu-basearekin lan egiteko klasea: taulak sortu, hasierako datuak
/// sartu eta sukaldari, osagai eta errezetak gehitu, aldatu eta ezabatu.
/// </summary>
public class ErrezetaDatuBasea
{
    // .db3 fitxategiaren bidea
    private string bidea;

    // Konexioa (lehen aldian irekitzen da)
    private SQLiteAsyncConnection? db;

    /// <summary>
    /// Eraikitzailea. Konexioa ez da hemen irekitzen, lehen erabileran baizik.
    /// </summary>
    /// <param name="bidea">Datu-base fitxategiaren bidea.</param>
    public ErrezetaDatuBasea(string bidea)
    {
        this.bidea = bidea;
    }

    /// <summary>
    /// Konexioa itzultzen du. Lehen aldian taulak sortzen ditu eta, hutsik
    /// badago, adibide-datuak sartzen ditu.
    /// </summary>
    /// <returns>Datu-basearen konexioa.</returns>
    private async Task<SQLiteAsyncConnection> Konexioa()
    {
        // Irekita badago, berrerabili
        if (db != null) return db;

        var konexioa = new SQLiteAsyncConnection(bidea);
        await konexioa.CreateTableAsync<Sukaldaria>();
        await konexioa.CreateTableAsync<Osagaia>();
        await konexioa.CreateTableAsync<Errezeta>();
        await konexioa.CreateTableAsync<ErrezetaOsagaia>();

        // Sukaldaririk ez badago, adibideak sartu
        if (await konexioa.Table<Sukaldaria>().CountAsync() == 0)
            await konexioa.RunInTransactionAsync(HasierakoDatuak);

        db = konexioa;
        return db;
    }

    // ----- Sukaldariak -----

    /// <summary>
    /// Sukaldari guztiak lortzen ditu, izenez ordenatuta.
    /// </summary>
    /// <returns>Sukaldarien zerrenda.</returns>
    public async Task<List<Sukaldaria>> LortuSukaldariakAsync()
    {
        var db = await Konexioa();
        var lista = await db.Table<Sukaldaria>().ToListAsync();
        return lista.OrderBy(s => s.IzenOsoa).ToList();
    }

    /// <summary>
    /// Sukaldaria gordetzen du. Id-a 0 bada berria sartzen da, bestela eguneratu.
    /// </summary>
    /// <param name="sukaldaria">Gorde beharreko sukaldaria.</param>
    /// <returns>Sukaldariaren Id-a.</returns>
    public async Task<int> GordeSukaldariaAsync(Sukaldaria sukaldaria)
    {
        var db = await Konexioa();
        if (sukaldaria.Id == 0)
            await db.InsertAsync(sukaldaria); // Id berria objektuan jartzen du
        else
            await db.UpdateAsync(sukaldaria);
        return sukaldaria.Id;
    }

    /// <summary>
    /// Sukaldaria ezabatzen du, bere errezetekin batera.
    /// </summary>
    /// <param name="id">Sukaldariaren Id-a.</param>
    /// <returns>Ezabaketaren zeregina.</returns>
    public async Task EzabatuSukaldariaAsync(int id)
    {
        var db = await Konexioa();
        await db.RunInTransactionAsync(k =>
        {
            // Lehenik errezeten osagaiak, gero errezetak eta azkenik sukaldaria
            k.Execute("DELETE FROM ErrezetaOsagaia WHERE ErrezetaId IN (SELECT Id FROM Errezeta WHERE SukaldariaId = ?)", id);
            k.Execute("DELETE FROM Errezeta WHERE SukaldariaId = ?", id);
            k.Execute("DELETE FROM Sukaldaria WHERE Id = ?", id);
        });
    }

    // ----- Osagaiak -----

    /// <summary>
    /// Osagai guztiak lortzen ditu, izenez ordenatuta.
    /// </summary>
    /// <returns>Osagaien zerrenda.</returns>
    public async Task<List<Osagaia>> LortuOsagaiakAsync()
    {
        var db = await Konexioa();
        var lista = await db.Table<Osagaia>().ToListAsync();
        return lista.OrderBy(o => o.Izena).ToList();
    }

    /// <summary>
    /// Osagaia izenez bilatzen du (maiuskulak berdin). Ez badago, sortu egiten du.
    /// </summary>
    /// <param name="izena">Osagaiaren izena.</param>
    /// <returns>Osagaiaren Id-a.</returns>
    public async Task<int> LortuEdoSortuOsagaiaAsync(string izena)
    {
        var db = await Konexioa();
        izena = izena.Trim();

        // SQLite-k maiuskulak bereizten ditu, beraz hemen konparatzen dugu
        var osagaiak = await db.Table<Osagaia>().ToListAsync();
        foreach (var o in osagaiak)
        {
            if (o.Izena.ToLower() == izena.ToLower())
                return o.Id;
        }

        // Ez dago: berria sortu
        var berria = new Osagaia { Izena = izena };
        await db.InsertAsync(berria);
        return berria.Id;
    }

    // ----- Errezetak -----

    /// <summary>
    /// Errezeta guztiak lortzen ditu, sukaldariaren izenarekin eta osagaiekin.
    /// </summary>
    /// <returns>Errezeten zerrenda, izenez ordenatuta.</returns>
    public async Task<List<ErrezetaIkuspegia>> LortuErrezetakAsync()
    {
        var db = await Konexioa();
        // Taulak osorik kargatu eta lotura memorian egin (datu gutxi daude)
        var errezetak = await db.Table<Errezeta>().ToListAsync();
        var sukaldariak = await db.Table<Sukaldaria>().ToListAsync();
        var osagaiak = await db.Table<Osagaia>().ToListAsync();
        var loturak = await db.Table<ErrezetaOsagaia>().ToListAsync();

        var emaitza = new List<ErrezetaIkuspegia>();
        foreach (var e in errezetak)
        {
            // Sukaldaria ez badago null izango da
            var sukaldaria = sukaldariak.FirstOrDefault(s => s.Id == e.SukaldariaId);

            // Errezeta honen osagaiak bilatu
            var lerroak = new List<OsagaiLerroa>();
            foreach (var l in loturak)
            {
                if (l.ErrezetaId != e.Id) continue;
                var osagaia = osagaiak.FirstOrDefault(o => o.Id == l.OsagaiaId);
                lerroak.Add(new OsagaiLerroa
                {
                    OsagaiaId = l.OsagaiaId,
                    Izena = osagaia != null ? osagaia.Izena : "?",
                    Kantitatea = l.Kantitatea,
                    Unitatea = l.Unitatea
                });
            }

            emaitza.Add(new ErrezetaIkuspegia
            {
                Id = e.Id,
                Izena = e.Izena,
                SukaldaritzaMota = e.SukaldaritzaMota,
                Zailtasuna = e.Zailtasuna,
                DenboraMin = e.DenboraMin,
                Balorazioa = e.Balorazioa,
                Argibideak = e.Argibideak,
                SukaldariaId = e.SukaldariaId,
                SukaldariIzena = sukaldaria != null ? sukaldaria.IzenOsoa : "?",
                Osagaiak = lerroak.OrderBy(x => x.Izena).ToList()
            });
        }

        return emaitza.OrderBy(e => e.Izena).ToList();
    }

    /// <summary>
    /// Errezeta berria eta bere osagaiak sartzen ditu transakzio batean.
    /// </summary>
    /// <param name="errezeta">Errezeta berria.</param>
    /// <param name="lerroak">Errezetaren osagaiak.</param>
    /// <returns>Errezeta berriaren Id-a.</returns>
    public async Task<int> GehituErrezetaAsync(Errezeta errezeta, List<ErrezetaOsagaia> lerroak)
    {
        var db = await Konexioa();
        await db.RunInTransactionAsync(k =>
        {
            k.Insert(errezeta);
            foreach (var l in lerroak)
            {
                l.ErrezetaId = errezeta.Id; // Insert ondoren errezetak Id-a du
                k.Insert(l);
            }
        });
        return errezeta.Id;
    }

    /// <summary>
    /// Errezeta eguneratzen du. Osagai zaharrak ezabatu eta berriak sartzen dira.
    /// </summary>
    /// <param name="errezeta">Errezeta datu berriekin.</param>
    /// <param name="lerroak">Osagai berriak.</param>
    /// <returns>Eguneraketaren zeregina.</returns>
    public async Task EguneratuErrezetaAsync(Errezeta errezeta, List<ErrezetaOsagaia> lerroak)
    {
        var db = await Konexioa();
        await db.RunInTransactionAsync(k =>
        {
            k.Update(errezeta);
            k.Execute("DELETE FROM ErrezetaOsagaia WHERE ErrezetaId = ?", errezeta.Id);
            foreach (var l in lerroak)
            {
                l.Id = 0; // lerro berri gisa sartzeko
                l.ErrezetaId = errezeta.Id;
                k.Insert(l);
            }
        });
    }

    /// <summary>
    /// Errezeta eta bere osagaiak ezabatzen ditu.
    /// </summary>
    /// <param name="id">Errezetaren Id-a.</param>
    /// <returns>Ezabaketaren zeregina.</returns>
    public async Task EzabatuErrezetaAsync(int id)
    {
        var db = await Konexioa();
        await db.RunInTransactionAsync(k =>
        {
            k.Execute("DELETE FROM ErrezetaOsagaia WHERE ErrezetaId = ?", id);
            k.Execute("DELETE FROM Errezeta WHERE Id = ?", id);
        });
    }

    /// <summary>
    /// Datu-basea hutsik dagoenean sartzen diren adibide-datuak.
    /// </summary>
    /// <param name="k">Transakzioaren konexioa.</param>
    private static void HasierakoDatuak(SQLiteConnection k)
    {
        // Lehenik osagaiak eta sukaldaria, haien Id-ak behar ditugulako
        var patata = new Osagaia { Izena = "Patata" };
        var hegaluzea = new Osagaia { Izena = "Hegaluzea" };
        k.Insert(patata);
        k.Insert(hegaluzea);

        var aitor = new Sukaldaria
        {
            Izena = "Aitor",
            Abizenak = "Egiguren Uranga",
            Herrialdea = "Euskal Herria",
            Espezialitatea = "Tradizionala"
        };
        k.Insert(aitor);

        var marmitakoa = new Errezeta
        {
            Izena = "Marmitakoa",
            SukaldaritzaMota = "Euskal sukaldaritza",
            Zailtasuna = "Ertaina",
            DenboraMin = 45,
            Balorazioa = 9.5,
            SukaldariaId = aitor.Id,
            Argibideak = "1. Prestatu sofritoa tipula, piper eta tomatearekin.\n2. Gehitu patatak ukitu batean moztuta eta arrain-salda.\n3. Egosi 25 minutuz eta gehitu hegaluze zatiak amaieran."
        };
        k.Insert(marmitakoa);

        // Marmitakoaren osagaiak
        k.Insert(new ErrezetaOsagaia { ErrezetaId = marmitakoa.Id, OsagaiaId = patata.Id, Kantitatea = 800, Unitatea = "g" });
        k.Insert(new ErrezetaOsagaia { ErrezetaId = marmitakoa.Id, OsagaiaId = hegaluzea.Id, Kantitatea = 400, Unitatea = "g" });
    }
}
