using FurkanCAT_23010310022_Odev3.Services;
using System.Collections.ObjectModel;

namespace FurkanCAT_23010310022_Odev3;

public partial class Yapilacaklar : ContentPage
{
    public ObservableCollection<ToDoItem> yapilacaklarItems { get; set; } = new();

    public Yapilacaklar()
    {
        InitializeComponent();
        BindingContext = this;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing(); //Sayfa açýldýðýnda yapýlacaklar listesini yükle
        await ListeyiYukle();
    }

    private async Task ListeyiYukle()
    {
        yapilacaklarItems.Clear();
        var list = await FirebaseServis.GetAllAsync(); //Firebase'den tüm yapýlacaklarý al
        foreach (var item in list)
            yapilacaklarItems.Add(item);
    }


    private async void EkleClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new GorevDetay(null)); //Görev detay sayfasýna git
    }

    private async void DuzenleClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is ToDoItem item)
        {
            await Navigation.PushModalAsync(new GorevDetay(item)); //Görev detay sayfasýna git
        }

    }

    private async void SilClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is ToDoItem item)
        {
            var confirm = await DisplayAlertAsync("Silinsin mi?", "Bu görevi silmek istiyor musunuz?", "Sil", "Ýptal");//Silme onayý al
            if (!confirm) return;

            try
            {
                await FirebaseServis.DeleteAsync(item.Id); //Firebase'den sil

                yapilacaklarItems.Remove(item);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Hata", ex.Message, "Tamam");
            }
        }
    }

    private async void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox chk && chk.BindingContext is ToDoItem item)
        {
            item.TamamlandiMi = e.Value; // UI'dan gelen deðer
            try
            {
                await FirebaseServis.UpdateAsync(item); // Firebase'e yaz
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Hata", ex.Message, "Tamam");
            }
        }
    }
}