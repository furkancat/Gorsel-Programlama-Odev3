using FurkanCAT_23010310022_Odev3.Services;

namespace FurkanCAT_23010310022_Odev3;

public partial class Register : ContentPage
{
	public Register()
	{
		InitializeComponent();
	}

    private void OnGotoLoginButtonClicked(object sender, EventArgs e)
    {
        Navigation.PopModalAsync();// Giriþ sayfasýna dön
    }

    private async void OnRegisterButtonClicked(object sender, EventArgs e)
    {
        string message = "";
        var res = await FirebaseServis.Register(UsernameEntry.Text, EmailEntry.Text, PasswordEntry.Text, ref message);// Firebase'e kaydet
        if (res == true)
        {
            await DisplayAlertAsync("Kayýt baþarýlý", "Hesabýnýz oluþturuldu.", "Tamam");
        }
        else
        {
            await DisplayAlertAsync("Kayýt baþarýsýz", message, "Tamam");
        }
    }
}