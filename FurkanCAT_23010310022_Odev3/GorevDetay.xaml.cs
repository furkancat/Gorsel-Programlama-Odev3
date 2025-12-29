
using FurkanCAT_23010310022_Odev3.Services;

namespace FurkanCAT_23010310022_Odev3;

public partial class GorevDetay : ContentPage
{
    private ToDoItem? _item;

    public GorevDetay(ToDoItem? existing = null)
    {
        InitializeComponent();
        _item = existing; // Düzenleme için mevcut kayýdý al
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_item != null)
        {
            // Mevcut kaydý UI'ya bas
            txtBaslik.Text = _item.Baslik;
            txtDetay.Text = _item.Aciklama;

            // Tarih ve saat kombine DateTime içinde; UI'ya ayrý ayrý bas
            dpTarih.Date = _item.Tarih.Date;
            tpSaat.Time = _item.Tarih.TimeOfDay;
        }
        else
        {
            // Varsayýlan: bugün ve mevcut saat
            dpTarih.Date = DateTime.Today;
            tpSaat.Time = DateTime.Now.TimeOfDay;
        }
    }

    private async void Tamam_Clicked(object sender, EventArgs e)
    {
        var baslik = (txtBaslik.Text ?? "").Trim();
        var detay = (txtDetay.Text ?? "").Trim();
        if (string.IsNullOrWhiteSpace(baslik))
        {
            await DisplayAlertAsync("Uyarý", "Görev baþlýðý zorunludur.", "Tamam");
            return;
        }

        // Tarih + Saat'i birleþtir
        var tarihSaat = dpTarih.Date + tpSaat.Time;

        // Ekleme mi düzenleme mi?
        var kayit = _item ?? new ToDoItem();
        kayit.Baslik = baslik;
        kayit.Aciklama = detay;
        kayit.Tarih = (DateTime)tarihSaat;

        // Firebase'e kaydet
        string message = "";
        var ok = FirebaseServis.YapilacakEkle(kayit, ref message);
        if (!ok)
        {
            await DisplayAlertAsync("Hata", message, "Tamam");
            return;
        }

        // Liste sayfasýna dön
        await Navigation.PopModalAsync();
    }

    private async void Iptal_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}