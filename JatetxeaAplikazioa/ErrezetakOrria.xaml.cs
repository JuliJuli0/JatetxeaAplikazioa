using JatetxeaAplikazioa.Modeloak;

namespace JatetxeaAplikazioa.Bistak;

/// <summary>
/// Errezeten orria: zerrenda, bilaketa, denbora-iragazkia eta xehetasunak.
/// </summary>
public partial class ErrezetakOrria : ContentPage
{
    // Errezeta guztiak, iragazi gabe
    private List<ErrezetaIkuspegia> errezetak = new();

    // Hautatutako errezeta (null = bat ere ez)
    private ErrezetaIkuspegia? hautatua;

    // Kontrolak kodetik aldatzean gertaerak ez exekutatzeko
    private bool prest = false;

    /// <summary>
    /// Eraikitzailea. Bilaketa-irizpideen zerrenda betetzen du.
    /// </summary>
    public ErrezetakOrria()
    {
        InitializeComponent();
        IrizpideHautatzailea.ItemsSource = Katalogoa.BilaketaIrizpideak;
        IrizpideHautatzailea.SelectedIndex = 0; // "Denak"
        prest = true;
    }

    /// <summary>
    /// Orria agertzean errezetak kargatzen dira. Beste orri batek errezeta bat
    /// eskatu badu, iragazkiak garbitu eta hura hautatzen da.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            errezetak = await App.DatuBasea.LortuErrezetakAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan dira errezetak kargatu: " + ex.Message, "Ados");
            return;
        }

        // Beste orriak utzitako Id-a hartu eta garbitu
        int? zain = App.ZainErrezetaId;
        App.ZainErrezetaId = null;

        // Beste orri batetik errezeta bat eskatu badute, iragazkiak garbitu
        if (zain != null)
        {
            prest = false;
            BilaketaKutxa.Text = "";
            IrizpideHautatzailea.SelectedIndex = 0;
            DenboraGraduatzailea.Value = 20;
            DenboraEtiketa.Text = "Mugarik gabe";
            prest = true;
        }

        Iragazi(zain);
    }

    /// <summary>
    /// Bilaketa-testua aldatzean zerrenda iragazten du.
    /// </summary>
    /// <param name="sender">Bilaketa-kutxa.</param>
    /// <param name="e">Testu zaharra eta berria.</param>
    private void BilaketaAldatuta(object? sender, TextChangedEventArgs e)
    {
        if (prest) Iragazi();
    }

    /// <summary>
    /// Bilaketa-irizpidea aldatzean zerrenda iragazten du.
    /// </summary>
    /// <param name="sender">Irizpideen hautatzailea.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private void IrizpideaAldatuta(object? sender, EventArgs e)
    {
        if (prest) Iragazi();
    }

    /// <summary>
    /// Denbora-slider-a mugitzean etiketa eguneratu eta zerrenda iragazten du.
    /// </summary>
    /// <param name="sender">Denbora-slider-a.</param>
    /// <param name="e">Balio zaharra eta berria.</param>
    private void DenboraAldatuta(object? sender, ValueChangedEventArgs e)
    {
        if (!prest) return;

        // Slider-a zenbaki osoetara borobildu
        double balioa = Math.Round(e.NewValue);
        if (balioa != DenboraGraduatzailea.Value)
        {
            DenboraGraduatzailea.Value = balioa;
            return;
        }

        // Slider-aren balioa (1-20) minututara pasatu
        int minutuak = (int)balioa * Katalogoa.DenboraPausoa;
        if (minutuak >= Katalogoa.DenboraMax)
            DenboraEtiketa.Text = "Mugarik gabe";
        else
            DenboraEtiketa.Text = "Gehienez " + minutuak + " min";

        Iragazi();
    }

    /// <summary>
    /// Errezetak iragazten ditu denbora, testua eta irizpidearen arabera.
    /// </summary>
    /// <param name="hautatuId">Iragazi ondoren hautatu beharreko errezeta. null bada, lehengoa mantentzen da.</param>
    private void Iragazi(int? hautatuId = null)
    {
        string testua = (BilaketaKutxa.Text ?? "").Trim().ToLower();
        int maxMinutuak = (int)DenboraGraduatzailea.Value * Katalogoa.DenboraPausoa;
        string irizpidea = IrizpideHautatzailea.SelectedItem as string ?? Katalogoa.IrizpideDenak;

        // Id-rik ez bada pasatzen, orain hautatuta dagoena mantendu
        if (hautatuId == null && hautatua != null)
            hautatuId = hautatua.Id;

        var lista = new List<ErrezetaIkuspegia>();
        foreach (var e in errezetak)
        {
            // Slider-a bukaeran badago ez dago denbora-mugarik
            if (maxMinutuak < Katalogoa.DenboraMax && e.DenboraMin > maxMinutuak)
                continue;
            if (testua != "" && !BatDator(e, testua, irizpidea))
                continue;
            lista.Add(e);
        }

        ErrezetaZerrenda.ItemsSource = lista;

        // Lehengoa hautatu, eta ez badago lehenengoa
        var hautatzeko = lista.FirstOrDefault(e => e.Id == hautatuId);
        if (hautatzeko == null)
            hautatzeko = lista.FirstOrDefault();

        ErrezetaZerrenda.SelectedItem = hautatzeko;
        Erakutsi(hautatzeko);
    }

    /// <summary>
    /// Errezetak bilaketa-testua duen begiratzen du, irizpidearen arabera.
    /// </summary>
    /// <param name="e">Begiratu beharreko errezeta.</param>
    /// <param name="testua">Bilatzen den testua (minuskulaz).</param>
    /// <param name="irizpidea">Hautatutako irizpidea.</param>
    /// <returns>true bat badator, bestela false.</returns>
    private bool BatDator(ErrezetaIkuspegia e, string testua, string irizpidea)
    {
        bool izena = e.Izena.ToLower().Contains(testua);
        bool sukaldaria = e.SukaldariIzena.ToLower().Contains(testua);
        bool mota = e.SukaldaritzaMota.ToLower().Contains(testua);
        bool osagaia = e.Osagaiak.Any(o => o.Izena.ToLower().Contains(testua));

        // Irizpidearen arabera eremu bat edo denak begiratu
        if (irizpidea == Katalogoa.IrizpideIzena) return izena;
        if (irizpidea == Katalogoa.IrizpideSukaldaria) return sukaldaria;
        if (irizpidea == Katalogoa.IrizpideOsagaia) return osagaia;
        if (irizpidea == Katalogoa.IrizpideMota) return mota;
        return izena || sukaldaria || mota || osagaia;
    }

    /// <summary>
    /// Zerrendan errezeta bat sakatzean bere datuak erakusten ditu.
    /// </summary>
    /// <param name="sender">Errezeten zerrenda.</param>
    /// <param name="e">Hautapen berria.</param>
    private void ErrezetaHautatuta(object? sender, SelectionChangedEventArgs e)
    {
        Erakutsi(e.CurrentSelection.FirstOrDefault() as ErrezetaIkuspegia);
    }

    /// <summary>
    /// Errezetaren xehetasunak eskuinean erakusten ditu.
    /// </summary>
    /// <param name="errezeta">Erakutsi beharreko errezeta, edo null.</param>
    private void Erakutsi(ErrezetaIkuspegia? errezeta)
    {
        hautatua = errezeta;
        bool badago = errezeta != null;

        // XAML-eko Binding-ak errezeta honi lotu
        XehetasunPanela.BindingContext = errezeta;
        XehetasunPanela.IsVisible = badago;
        HutsikEtiketa.IsVisible = !badago;
        EditatuBotoia.IsEnabled = badago;
        EzabatuBotoia.IsEnabled = badago;
    }

    /// <summary>
    /// Formularioa irekitzen du errezeta berri bat sortzeko.
    /// </summary>
    /// <param name="sender">Gehitu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void GehituSakatuta(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ErrezetaFormularioa());
    }

    /// <summary>
    /// Formularioa irekitzen du hautatutako errezeta editatzeko.
    /// </summary>
    /// <param name="sender">Editatu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void EditatuSakatuta(object? sender, EventArgs e)
    {
        if (hautatua == null) return;
        await Navigation.PushAsync(new ErrezetaFormularioa(hautatua.Id));
    }

    /// <summary>
    /// Sukaldarien orrira joaten da errezetaren sukaldaria hautatuta.
    /// </summary>
    /// <param name="sender">Ikusi sukaldaria botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void IkusiSukaldariaSakatuta(object? sender, EventArgs e)
    {
        if (hautatua == null) return;
        // Sukaldarien orriak Id hau irakurriko du
        App.ZainSukaldariaId = hautatua.SukaldariaId;
        await Shell.Current.GoToAsync("//SukaldariakOrria");
    }

    /// <summary>
    /// Hautatutako errezeta ezabatzen du, lehenik baieztapena eskatuta.
    /// </summary>
    /// <param name="sender">Ezabatu botoia.</param>
    /// <param name="e">Gertaeraren datuak.</param>
    private async void EzabatuSakatuta(object? sender, EventArgs e)
    {
        if (hautatua == null) return;

        bool bai = await DisplayAlertAsync("Errezeta ezabatu",
            "\"" + hautatua.Izena + "\" errezeta ezabatu nahi duzu? Ezin izango da desegin.", "Bai", "Ez");
        if (!bai) return;

        try
        {
            await App.DatuBasea.EzabatuErrezetaAsync(hautatua.Id);
            errezetak = await App.DatuBasea.LortuErrezetakAsync(); // zerrenda berriro kargatu
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Errorea", "Ezin izan da ezabatu: " + ex.Message, "Ados");
            return;
        }

        hautatua = null;
        Iragazi();
    }
}
