using FurkanCAT_23010310022_Odev3.Services;
using System.Collections.ObjectModel;

namespace FurkanCAT_23010310022_Odev3;

public partial class DovizKurlari : ContentPage
{
    public DovizKurlari()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing(); //Sayfa açýldýðýnda kurlarý yükle
        await KurlariYukle();
    }

    private async Task KurlariYukle()
    {
        loadingIndicator.IsRunning = true; //Kurlar yüklenirken activity indicatoru çalýþtýr ve göster
        loadingIndicator.IsVisible = true;

        var (tarih, liste) = await KurServis.GetKurlarAsync(); //Kurlarý al
        KurlarList.ItemsSource = liste;
        lblDate.Text = "Güncel Kurlar - Tarih: " + tarih;

        loadingIndicator.IsRunning = false; //Kurlar yüklendikten sonra activity indicatoru durdur ve gizle
        loadingIndicator.IsVisible = false;
    }

    private async void OnRefreshClicked(object sender, EventArgs e) //Yenile butonuna týklandýðýnda kurlarý yeniden yükle
    {
        await KurlariYukle();
    }

}