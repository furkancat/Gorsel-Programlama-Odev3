
using FurkanCAT_23010310022_Odev3.Services;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace FurkanCAT_23010310022_Odev3;

public partial class HavaDurumu : ContentPage
{
	ObservableCollection<Sehir> sehirler;
	public HavaDurumu()
	{
		InitializeComponent();
        lstSehirler.ItemsSource = SehirleriGetir();
    }

	ObservableCollection<Sehir> SehirleriGetir() //Þehirleri JSON dosyasýndan oku veya varsayýlan þehirleri yükle
    {
		string jsonAc = Path.Combine(FileSystem.AppDataDirectory, "sehirler1.json");
		if (File.Exists(jsonAc))
		{
			var json = File.ReadAllText(jsonAc); //JSON dosyasýný oku
            sehirler = JsonSerializer.Deserialize<ObservableCollection<Sehir>>(json);
        }
        else
        {
            sehirler = new ObservableCollection<Sehir>() //Varsayýlan þehirler
            {
                new Sehir { sehirAdi="Ýstanbul"},
                new Sehir { sehirAdi="Ankara"},
                new Sehir { sehirAdi="Bartýn"}
            };
        }

        return sehirler;
    }

    private async void SehirEkleClicked(object sender, EventArgs e)
    {
		var sehir = await DisplayPromptAsync("Þehir Ekle", "Lütfen Þehir Adý Girin:", "Tamam", "Ýptal",
			placeholder: "örn: Þereflikoçhisar"); //Kullanýcýdan þehir adý al

        if (sehir != null)
			sehirler.Add(new Sehir { sehirAdi = sehir });
    }

    private void SilClicked(object sender, EventArgs e)
    {
        var sehir = (sender as Button).CommandParameter as Sehir;
        sehirler.Remove(sehir);
    }

    private void UpdateClicked(object sender, EventArgs e) //Þehirin hava durumunu güncelle
    {
        var sehir = (sender as Button).CommandParameter as Sehir;
        var index = sehirler.IndexOf(sehir);
        sehirler.RemoveAt(index);
        sehirler.Insert(index, new Sehir() { sehirAdi = sehir.sehirAdi });
    }

    private void UpdateAllClicked(object sender, EventArgs e)// Tüm þehirlerin hava durumunu güncelle
    {
        for(int i=0; i<sehirler.Count; i++)
        {
            var sehir = sehirler[i];
            sehirler.RemoveAt(i);
            sehirler.Insert(i, new Sehir { sehirAdi = sehir.sehirAdi });

        }
    }

    private void ContentPage_Unloaded(object sender, EventArgs e) //Sayfa kapatýlýrken þehirleri JSON dosyasýna kaydet
    {
        string savefilepath = Path.Combine(FileSystem.AppDataDirectory, "sehirler1.json");
        var json = JsonSerializer.Serialize(sehirler); //Þehirleri JSON formatýna dönüþtür
        File.WriteAllText(savefilepath, json); //JSON dosyasýna yaz
    }
}