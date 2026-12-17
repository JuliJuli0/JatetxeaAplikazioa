using JatetxeaAplikazioa.Modeloak;

namespace JatetxeaAplikazioa.Bistak;

/// <summary>
/// Sukaldarien orria: zerrenda, bilaketa eta sukaldariak sortu, editatu eta ezabatu.
/// </summary>
public partial class SukaldariakOrria : ContentPage
{
    // Datu-basetik kargatutako datuak
    private List<Sukaldaria> sukaldariak = new();
    private List<ErrezetaIkuspegia> errezetak = new();

    // Hautatutako sukaldaria (null = bat ere ez)
    private Sukaldaria? hautatua;

    private bool editatzen = false; // formularioa irekita
    private bool berria = false;    // sukaldari berria sortzen

    /// <summary>
    /// Eraikitzailea.
    /// </summary>
    public SukaldariakOrria()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Orria agertzean datuak kargatzen dira. Errezeten orritik etorri bagara,
    /// sukaldari hori hautatzen da.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await KargatuDatuak();

        // Errezeten orriak utzitako Id-a hartu eta garbitu
        int? zain = App.ZainSukaldariaId;
        App.ZainSukaldariaId = null;

        // Bilaketan testua badago agian ez litzateke agertuko
        if (zain != null && !string.IsNullOrEmpty(BilaketaKutxa.Text))
            BilaketaKutxa.Text = "";

        Iragazi(zain);
    }

    /// <summary>
    /// Sukaldariak eta errezetak datu-basetik kargatzen ditu.
    /// </summary>
    /// <returns>Kargaren zeregina.</returns>
    private async Task KargatuDatuak()
    {
        try
        {
            sukaldariak = await App.DatuBasea.LortuSukaldariakAsync();
            errezetak = await App.DatuBasea.LortuErrezetakAsync(); // sukaldari bakoitzaren errezetak erakusteko
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan dira datuak kargatu: " + ex.Message, "Ados");
        }
    }

    /// <summary>
    /// Bilaketa-kutxan idaztean zerrenda iragazten du.
    /// </summary>
    /// <param name="sender">Bilaketa-kutxa.</param>
    /// <param name="e">Testu zaharra eta berria.</param>
    private void BilaketaAldatuta(object? sender, TextChangedEventArgs e)
    {
        Iragazi();
    }

    /// <summary>
    /// Sukaldariak iragazten ditu izena, herrialdea edo espezialitatearen arabera.
    /// </summary>
    /// <param name="hautatuId">Iragazi ondoren hautatu beharreko sukaldaria. null bada, lehengoa mantentzen da.</param>
    private void Iragazi(int? hautatuId = null)
    {
        string testua = (BilaketaKutxa.Text ?? "").Trim().ToLower();
        // Id-rik ez bada pasatzen, orain hautatuta dagoena mantendu
        if (hautatuId == null && hautatua != null)
            hautatuId = hautatua.Id;

        // Testua hutsik badago denak, bestela bat datozenak
        var lista = new List<Sukaldaria>();
        foreach (var s in sukaldariak)
        {
            if (testua == "" ||
                s.IzenOsoa.ToLower().Contains(testua) ||
                s.Herrialdea.ToLower().Contains(testua) ||
                s.Espezialitatea.ToLower().Contains(testua))
            {
                lista.Add(s);
            }
        }

        SukaldariZerrenda.ItemsSource = lista;

        // Berria sortzen ari bagara ez ukitu hautapena
        if (editatzen && berria) return;

        var hautatzeko = lista.FirstOrDefault(s => s.Id == hautatuId);
        if (hautatzeko == null)
            hautatzeko = lista.FirstOrDefault();
        Hautatu(hautatzeko);
    }

    /// <summary>
    /// Zerrendan sukaldari bat sakatzean bere datuak erakusten ditu.
    /// </summary>
    /// <param name="sender">Sukaldarien zerrenda.</param>
    /// <param name="e">Hautapen berria.</param>
    private void SukaldariaHautatuta(object? sender, SelectionChangedEventArgs e)
    {
        Erakutsi(e.CurrentSelection.FirstOrDefault() as Sukaldaria);
    }

    /// <summary>
    /// Sukaldaria kodetik hautatzen du (zerrendan markatu eta erakutsi).
    /// </summary>
    /// <param name="sukaldaria">Hautatu beharreko sukaldaria, edo null.</param>
    private void Hautatu(Sukaldaria? sukaldaria)
    {
        // SelectedItem aldatzean ez da beti SelectionChanged jaurtitzen, horregatik Erakutsi deitzen da
        SukaldariZerrenda.SelectedItem = sukaldaria;
        Erakutsi(sukaldaria);
    }

    /// <summary>
    /// Sukaldariaren datuak eta bere errezetak eskuinean jartzen ditu.
    /// </summary>
    /// <param name="sukaldaria">Erakutsi beharreko sukaldaria, edo null.</param>
    private void Erakutsi(Sukaldaria? sukaldaria)
    {
        hautatua = sukaldaria;
        XehetasunPanela.BindingContext = sukaldaria;

        // Sukaldari honen errezetak bakarrik
        var bereErrezetak = new List<ErrezetaIkuspegia>();
        if (sukaldaria != null)
            bereErrezetak = errezetak.Where(e => e.SukaldariaId == sukaldaria.Id).OrderBy(e => e.Izena).ToList();

        SukaldariErrezetak.ItemsSource = bereErrezetak;
        ErrezetenIzenburua.Text = "Sukaldariaren errezetak (" + bereErrezetak.Count + ")";

        EguneratuPanelak();
    }

    /// <summary>
    /// Eskuinean zer ikusten den erabakitzen du: oharra, xehetasunak edo formularioa.
    /// </summary>
    private void EguneratuPanelak()
    {
        // Formularioa irekita dagoen bitartean ezkerreko zerrenda blokeatu
        OharEtiketa.IsVisible = hautatua == null && !editatzen;
        XehetasunPanela.IsVisible = hautatua != null && !editatzen;
        FormularioPanela.IsVisible = editatzen;
        EzkerPanela.IsEnabled = !editatzen;
    }

    /// <summary>
    /// Formularioa hutsik irekitzen du sukaldari berri bat sortzeko.
    /// </summary>
    /// <param name="sender">Sukaldari berria botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void GehituSukaldariaSakatuta(object? sender, EventArgs e)
    {
        Hautatu(null); // hautapena kendu

        // Eremuak hustu
        IzenaSarrera.Text = "";
        AbizenakSarrera.Text = "";
        HerrialdeaSarrera.Text = "";
        EspezialitateaSarrera.Text = "";

        FormIzenburua.Text = "Sukaldari berria";
        berria = true;
        editatzen = true;
        EguneratuPanelak();
        Egiaztatu();
    }

    /// <summary>
    /// Formularioa hautatutako sukaldariaren datuekin irekitzen du.
    /// </summary>
    /// <param name="sender">Editatu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void EditatuSukaldariaSakatuta(object? sender, EventArgs e)
    {
        if (hautatua == null) return;

        // Eremuak sukaldariaren datuekin bete
        IzenaSarrera.Text = hautatua.Izena;
        AbizenakSarrera.Text = hautatua.Abizenak;
        HerrialdeaSarrera.Text = hautatua.Herrialdea;
        EspezialitateaSarrera.Text = hautatua.Espezialitatea;

        FormIzenburua.Text = "Sukaldariaren datuak editatu";
        berria = false;
        editatzen = true;
        EguneratuPanelak();
        Egiaztatu();
    }

    /// <summary>
    /// Formularioko eremu bat aldatzean egiaztatzen du.
    /// </summary>
    /// <param name="sender">Aldatutako eremua.</param>
    /// <param name="e">Testu zaharra eta berria.</param>
    private void FormularioaAldatuta(object? sender, TextChangedEventArgs e)
    {
        Egiaztatu();
    }

    // Gorde botoia eremu guztiak beteta badaude bakarrik
    /// <summary>
    /// Gorde botoia eremu guztiak beteta daudenean bakarrik gaitzen du.
    /// </summary>
    private void Egiaztatu()
    {
        GordeBotoia.IsEnabled =
            !string.IsNullOrWhiteSpace(IzenaSarrera.Text) &&
            !string.IsNullOrWhiteSpace(AbizenakSarrera.Text) &&
            !string.IsNullOrWhiteSpace(HerrialdeaSarrera.Text) &&
            !string.IsNullOrWhiteSpace(EspezialitateaSarrera.Text);
    }

    /// <summary>
    /// Formularioko datuak gordetzen ditu eta sukaldaria hautatzen du.
    /// </summary>
    /// <param name="sender">Gorde botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void GordeSukaldariaSakatuta(object? sender, EventArgs e)
    {
        // Id-a 0 bada berri gisa sartuko da
        var sukaldaria = new Sukaldaria();
        if (!berria && hautatua != null)
            sukaldaria.Id = hautatua.Id;
        sukaldaria.Izena = IzenaSarrera.Text.Trim();
        sukaldaria.Abizenak = AbizenakSarrera.Text.Trim();
        sukaldaria.Herrialdea = HerrialdeaSarrera.Text.Trim();
        sukaldaria.Espezialitatea = EspezialitateaSarrera.Text.Trim();

        try
        {
            int id = await App.DatuBasea.GordeSukaldariaAsync(sukaldaria);
            await KargatuDatuak();

            // Formularioa itxi eta gordetakoa hautatu
            editatzen = false;
            berria = false;
            Iragazi(id);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan da sukaldaria gorde: " + ex.Message, "Ados");
        }
    }

    /// <summary>
    /// Formularioa ixten du ezer gorde gabe.
    /// </summary>
    /// <param name="sender">Utzi botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void UtziEdizioaSakatuta(object? sender, EventArgs e)
    {
        editatzen = false;
        berria = false;

        // Berria sortzen ari bagina ez zegoen ezer hautatuta, lehenengoa hautatu
        if (hautatua == null)
            Hautatu((SukaldariZerrenda.ItemsSource as List<Sukaldaria>)?.FirstOrDefault());
        else
            EguneratuPanelak();
    }

    /// <summary>
    /// Hautatutako sukaldaria ezabatzen du, lehenik baieztapena eskatuta.
    /// </summary>
    /// <param name="sender">Ezabatu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void EzabatuSukaldariaSakatuta(object? sender, EventArgs e)
    {
        if (hautatua == null) return;

        // Zenbat errezeta ezabatuko diren mezuan esateko
        int kopurua = errezetak.Count(r => r.SukaldariaId == hautatua.Id);
        string mezua = hautatua.IzenOsoa + " ezabatu nahi duzu?";
        if (kopurua > 0)
            mezua = hautatua.IzenOsoa + " ezabatuko da, baita bere " + kopurua + " errezeta ere. Jarraitu nahi duzu?";

        bool bai = await DisplayAlertAsync("Sukaldaria ezabatu", mezua, "Bai", "Ez");
        if (!bai) return;

        try
        {
            await App.DatuBasea.EzabatuSukaldariaAsync(hautatua.Id);
            await KargatuDatuak();
            hautatua = null;
            Iragazi();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan da ezabatu: " + ex.Message, "Ados");
        }
    }

    // Errezeta batean klik bikoitza -> errezeten orrira joan
    /// <summary>
    /// Errezeta batean klik bikoitza eginez gero, errezeten orrira joaten da.
    /// </summary>
    /// <param name="sender">Sakatutako errezetaren Grid-a.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void ErrezetaKlikBikoitza(object? sender, TappedEventArgs e)
    {
        var grid = sender as BindableObject;
        if (grid?.BindingContext is ErrezetaIkuspegia errezeta)
        {
            App.ZainErrezetaId = errezeta.Id;
            await Shell.Current.GoToAsync("//ErrezetakOrria");
        }
    }

    /// <summary>
    /// Errezeten orrira joaten da.
    /// </summary>
    /// <param name="sender">Joan errezetetara botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void JoanErrezetetaraSakatuta(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ErrezetakOrria");
    }
}
