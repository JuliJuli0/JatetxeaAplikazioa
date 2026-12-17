using System.Collections.ObjectModel;
using System.Globalization;
using JatetxeaAplikazioa.Modeloak;

namespace JatetxeaAplikazioa.Bistak;

/// <summary>
/// Errezeta bat sortu edo editatzeko formularioa. Osagaiak lerroka gehitzen
/// dira eta Gorde sakatzean dena batera gordetzen da.
/// </summary>
public partial class ErrezetaFormularioa : ContentPage
{
    private int errezetaId; // 0 = berria
    private List<Sukaldaria> sukaldariak = new();
    private ObservableCollection<OsagaiLerroa> lerroak = new(); // pantailako osagaiak
    private OsagaiLerroa? editatzekoLerroa; // null = lerro berria
    private double balorazioa = 0;

    private bool prest = false;     // InitializeComponent bukatuta
    private bool kargatzen = false; // datuak kodetik jartzen
    private bool aldatuta = false;  // erabiltzaileak zerbait aldatu du
    private bool kargatuta = false; // errezeta behin kargatuta

    /// <summary>
    /// Eraikitzailea. Hautatzaileen zerrendak betetzen ditu.
    /// </summary>
    /// <param name="errezetaId">Editatu beharreko errezetaren Id-a, edo 0 berria sortzeko.</param>
    public ErrezetaFormularioa(int errezetaId = 0)
    {
        InitializeComponent();
        this.errezetaId = errezetaId;

        // Formularioa ez luzatzeko leiho handietan
        SizeChanged += (s, e) => EdukiNagusia.WidthRequest = Math.Clamp(Width, 320, 1100);

        // Hautatzaileen aukerak
        MotaHautatzailea.ItemsSource = Katalogoa.SukaldaritzaMotak;
        ZailtasunHautatzailea.ItemsSource = Katalogoa.Zailtasunak;
        UnitateHautatzailea.ItemsSource = Katalogoa.Unitateak;

        // Osagaien zerrenda lotu eta aldatzean egiaztatu
        BindableLayout.SetItemsSource(LerroenZerrenda, lerroak);
        lerroak.CollectionChanged += (s, e) => Egiaztatu();

        if (errezetaId != 0)
        {
            IzenburuEtiketa.Text = "Errezeta editatu";
            AzpiizenburuEtiketa.Text = "Aldatu errezetaren datuak eta osagaiak";
        }

        prest = true;
    }

    /// <summary>
    /// Orria agertzean sukaldariak kargatzen dira. Editatzen ari bagara,
    /// lehen aldian formularioa errezetaren datuekin betetzen da.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // Lehenik null, bestela ez da zerrenda berria marrazten
            SukaldariHautatzailea.ItemsSource = null;
            sukaldariak = await App.DatuBasea.LortuSukaldariakAsync();
            SukaldariHautatzailea.ItemsSource = sukaldariak;

            // Editatzen ari bagara, lehen aldian bakarrik bete
            if (!kargatuta && errezetaId != 0)
            {
                var denak = await App.DatuBasea.LortuErrezetakAsync();
                var errezeta = denak.FirstOrDefault(e => e.Id == errezetaId);
                if (errezeta != null)
                    BeteFormularioa(errezeta);
            }
            kargatuta = true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan dira datuak kargatu: " + ex.Message, "Ados");
        }

        Egiaztatu();
        aldatuta = false; // kargatzea ez da aldaketa
    }

    /// <summary>
    /// Formularioko eremuak errezeta baten datuekin betetzen ditu.
    /// </summary>
    /// <param name="errezeta">Editatu beharreko errezeta.</param>
    private void BeteFormularioa(ErrezetaIkuspegia errezeta)
    {
        kargatzen = true;

        IzenaSarrera.Text = errezeta.Izena;
        // Picker-ak objektua behar du, ez Id-a
        SukaldariHautatzailea.SelectedItem = sukaldariak.FirstOrDefault(s => s.Id == errezeta.SukaldariaId);
        MotaHautatzailea.SelectedItem = errezeta.SukaldaritzaMota;
        ZailtasunHautatzailea.SelectedItem = errezeta.Zailtasuna;
        DenboraSarrera.Text = errezeta.DenboraMin.ToString();
        balorazioa = errezeta.Balorazioa;
        ErakutsiBalorazioa();
        ArgibideakEditorea.Text = errezeta.Argibideak;

        // Kopiak egin, jatorrizkoak ez aldatzeko
        lerroak.Clear();
        foreach (var l in errezeta.Osagaiak)
        {
            lerroak.Add(new OsagaiLerroa
            {
                OsagaiaId = l.OsagaiaId,
                Izena = l.Izena,
                Kantitatea = l.Kantitatea,
                Unitatea = l.Unitatea
            });
        }

        kargatzen = false;
        aldatuta = false;
    }

    /// <summary>
    /// Testu-eremu bat aldatzean formularioa egiaztatzen du.
    /// </summary>
    /// <param name="sender">Aldatutako eremua.</param>
    /// <param name="e">Testu zaharra eta berria.</param>
    private void TestuaAldatuta(object? sender, TextChangedEventArgs e)
    {
        Egiaztatu();
    }

    /// <summary>
    /// Hautatzaile bat aldatzean formularioa egiaztatzen du.
    /// </summary>
    /// <param name="sender">Aldatutako hautatzailea.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void HautatzaileaAldatuta(object? sender, EventArgs e)
    {
        Egiaztatu();
    }

    // ----- Balorazioa -----

    /// <summary>
    /// Balorazioa 0,5 jaisten du (gutxienez 0).
    /// </summary>
    /// <param name="sender">- botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void JaitsiBalorazioaSakatuta(object? sender, EventArgs e)
    {
        if (balorazioa > 0)
        {
            balorazioa -= 0.5;
            ErakutsiBalorazioa();
        }
    }

    /// <summary>
    /// Balorazioa 0,5 igotzen du (gehienez 10).
    /// </summary>
    /// <param name="sender">+ botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void IgoBalorazioaSakatuta(object? sender, EventArgs e)
    {
        if (balorazioa < 10)
        {
            balorazioa += 0.5;
            ErakutsiBalorazioa();
        }
    }

    /// <summary>
    /// Balorazioa 0-10 artean mantendu eta etiketan idazten du.
    /// </summary>
    private void ErakutsiBalorazioa()
    {
        balorazioa = Math.Clamp(balorazioa, 0, 10);
        // Beti puntuarekin erakusteko (7.5)
        BalorazioEtiketa.Text = balorazioa.ToString("0.0", CultureInfo.InvariantCulture) + " / 10";
        Egiaztatu();
    }

    // ----- Egiaztapenak -----

    // Denbora zenbaki bat den eta 1-600 artean dagoen
    /// <summary>
    /// Denbora-eremua irakurri eta 1-600 artean dagoen begiratzen du.
    /// </summary>
    /// <param name="minutuak">Irakurritako minutuak.</param>
    /// <returns>true zenbaki zuzena bada eta muga barruan badago.</returns>
    private bool DenboraOndo(out int minutuak)
    {
        // NumberStyles.None: zeinurik gabe ("-5" ez da onartzen)
        bool ondo = int.TryParse(DenboraSarrera.Text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out minutuak);
        return ondo && minutuak >= Katalogoa.DenboraMin && minutuak <= Katalogoa.DenboraMax;
    }

    /// <summary>
    /// Nahitaezko eremuak begiratzen ditu, zer falta den erakusten du
    /// eta dena ondo badago Gorde botoia gaitzen du.
    /// </summary>
    private void Egiaztatu()
    {
        if (!prest) return;
        if (!kargatzen) aldatuta = true;

        // Falta diren eremuak hemen gordetzen dira
        var falta = new List<string>();
        if (string.IsNullOrWhiteSpace(IzenaSarrera.Text)) falta.Add("Izena");
        if (SukaldariHautatzailea.SelectedItem == null) falta.Add("Sukaldaria");
        if (MotaHautatzailea.SelectedItem == null) falta.Add("Sukaldaritza mota");
        if (ZailtasunHautatzailea.SelectedItem == null) falta.Add("Zailtasuna");

        bool denboraOndo = DenboraOndo(out _);
        if (!denboraOndo) falta.Add("Prestaketa-denbora (1-600)");
        DenboraErrorea.IsVisible = !denboraOndo;

        if (lerroak.Count == 0) falta.Add("gutxienez osagai bat");
        LerrorikEzEtiketa.IsVisible = lerroak.Count == 0;

        // Ezer falta ez bada Gorde gaitu
        FaltaEtiketa.Text = falta.Count > 0 ? "Falta da: " + string.Join(", ", falta) : "";
        FaltaEtiketa.IsVisible = falta.Count > 0;
        GordeBotoia.IsEnabled = falta.Count == 0;
    }

    // ----- Osagaiak -----

    /// <summary>
    /// Osagai-lerroa gehitzen du, edo editatzen ari den lerroa ordezkatzen du.
    /// Osagaia ez badago, datu-basean sortzen da.
    /// </summary>
    /// <param name="sender">Gehitu / Eguneratu osagaia botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void GehituLerroaSakatuta(object? sender, EventArgs e)
    {
        LerroErrorea.IsVisible = false;

        // 1. Izena
        string izena = (OsagaiSarrera.Text ?? "").Trim();
        if (izena == "")
        {
            LerroErroreaErakutsi("Idatzi osagai baten izena.");
            return;
        }

        // 2. Kantitatea (koma edo puntua onartu)
        string kantitateTestua = (KantitateSarrera.Text ?? "").Trim().Replace(',', '.');
        double kantitatea;
        if (!double.TryParse(kantitateTestua, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out kantitatea)
            || kantitatea <= 0 || kantitatea > 100000)
        {
            LerroErroreaErakutsi("Sartu kantitate zuzen bat (0 baino handiagoa).");
            return;
        }

        // 3. Unitatea
        string? unitatea = UnitateHautatzailea.SelectedItem as string;
        if (unitatea == null)
        {
            LerroErroreaErakutsi("Aukeratu unitatea.");
            return;
        }

        try
        {
            // Osagaia bilatu edo sortu
            int osagaiaId = await App.DatuBasea.LortuEdoSortuOsagaiaAsync(izena);

            // Osagai bera ezin da bi aldiz egon
            if (lerroak.Any(l => l.OsagaiaId == osagaiaId && l != editatzekoLerroa))
            {
                LerroErroreaErakutsi("\"" + izena + "\" dagoeneko errezeta honetan dago.");
                return;
            }

            var lerroa = new OsagaiLerroa
            {
                OsagaiaId = osagaiaId,
                Izena = izena,
                Kantitatea = kantitatea,
                Unitatea = unitatea
            };

            int pos = editatzekoLerroa != null ? lerroak.IndexOf(editatzekoLerroa) : -1;
            if (pos >= 0)
                lerroak[pos] = lerroa; // leku berean ordezkatu
            else
                lerroak.Add(lerroa);

            GarbituLerroa(); // hurrengo osagaiarentzat hustu
        }
        catch (Exception ex)
        {
            LerroErroreaErakutsi("Errorea osagaia gordetzean: " + ex.Message);
        }
    }

    /// <summary>
    /// Lerro baten datuak goiko eremuetara eramaten ditu editatzeko.
    /// </summary>
    /// <param name="sender">Lerroko Editatu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void EditatuLerroaSakatuta(object? sender, EventArgs e)
    {
        var botoia = sender as BindableObject;
        if (botoia?.BindingContext is not OsagaiLerroa lerroa) return;

        editatzekoLerroa = lerroa;
        OsagaiSarrera.Text = lerroa.Izena;
        KantitateSarrera.Text = lerroa.KantitateTestua;
        UnitateHautatzailea.SelectedItem = lerroa.Unitatea;

        LerroErrorea.IsVisible = false;
        // Botoiaren testua aldatu editatzen ari garela adierazteko
        GehituLerroaBotoia.Text = "Eguneratu osagaia";
        UtziLerroaBotoia.IsVisible = true;
    }

    /// <summary>
    /// Lerro bat zerrendatik kentzen du.
    /// </summary>
    /// <param name="sender">Lerroko Ezabatu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void KenduLerroaSakatuta(object? sender, EventArgs e)
    {
        var botoia = sender as BindableObject;
        if (botoia?.BindingContext is not OsagaiLerroa lerroa) return;

        // Editatzen ari ginena bada, eremuak ere hustu
        if (lerroa == editatzekoLerroa)
            GarbituLerroa();
        lerroak.Remove(lerroa);
    }

    /// <summary>
    /// Lerroaren edizioa bertan behera uzten du.
    /// </summary>
    /// <param name="sender">Osagaien Utzi botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void UtziLerroaSakatuta(object? sender, EventArgs e)
    {
        GarbituLerroa();
    }

    /// <summary>
    /// Osagaien eremuak hustu eta botoiak hasierako egoerara itzultzen ditu.
    /// </summary>
    private void GarbituLerroa()
    {
        editatzekoLerroa = null;
        OsagaiSarrera.Text = "";
        KantitateSarrera.Text = "";
        UnitateHautatzailea.SelectedItem = null;
        LerroErrorea.IsVisible = false;
        GehituLerroaBotoia.Text = "Gehitu osagaia";
        UtziLerroaBotoia.IsVisible = false;
    }

    /// <summary>
    /// Osagaien atalean errore-mezu bat erakusten du.
    /// </summary>
    /// <param name="mezua">Erakutsi beharreko testua.</param>
    private void LerroErroreaErakutsi(string mezua)
    {
        LerroErrorea.Text = mezua;
        LerroErrorea.IsVisible = true;
    }

    // ----- Gorde eta utzi -----

    /// <summary>
    /// Errezeta eta bere osagaiak gordetzen ditu eta aurreko orrira itzultzen da.
    /// </summary>
    /// <param name="sender">Gorde botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void GordeSakatuta(object? sender, EventArgs e)
    {
        // Botoia desgaituta egon beharko luke, baina badaezpada begiratu
        if (!DenboraOndo(out int minutuak)) return;

        var sukaldaria = SukaldariHautatzailea.SelectedItem as Sukaldaria;
        var mota = MotaHautatzailea.SelectedItem as string;
        var zailtasuna = ZailtasunHautatzailea.SelectedItem as string;
        if (sukaldaria == null || mota == null || zailtasuna == null || lerroak.Count == 0) return;

        // Formularioko datuekin errezeta sortu
        var errezeta = new Errezeta
        {
            Id = errezetaId, // 0 bada berria
            Izena = IzenaSarrera.Text.Trim(),
            SukaldariaId = sukaldaria.Id,
            SukaldaritzaMota = mota,
            Zailtasuna = zailtasuna,
            DenboraMin = minutuak,
            Balorazioa = balorazioa,
            Argibideak = (ArgibideakEditorea.Text ?? "").Trim()
        };

        // Pantailako lerroak datu-baseko lotura bihurtu
        var loturak = new List<ErrezetaOsagaia>();
        foreach (var l in lerroak)
        {
            loturak.Add(new ErrezetaOsagaia { OsagaiaId = l.OsagaiaId, Kantitatea = l.Kantitatea, Unitatea = l.Unitatea });
        }

        try
        {
            if (errezetaId == 0)
            {
                App.ZainErrezetaId = await App.DatuBasea.GehituErrezetaAsync(errezeta, loturak);
            }
            else
            {
                await App.DatuBasea.EguneratuErrezetaAsync(errezeta, loturak);
                App.ZainErrezetaId = errezetaId;
            }
            await Navigation.PopAsync(); // errezeten orriak hau hautatuko du
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan da errezeta gorde: " + ex.Message, "Ados");
        }
    }

    /// <summary>
    /// Aurreko orrira itzultzen da. Aldaketak badaude, lehenik galdetzen du.
    /// </summary>
    /// <param name="sender">Utzi botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void UtziSakatuta(object? sender, EventArgs e)
    {
        // Ezer aldatu ez bada galdetu gabe irten
        if (aldatuta)
        {
            bool irten = await DisplayAlertAsync("Utzi", "Sartutako datuak galduko dira. Irten nahi duzu?", "Bai", "Ez");
            if (!irten) return;
        }
        await Navigation.PopAsync();
    }
}
