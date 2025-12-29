using FurkanCAT_23010310022_Odev3.Services;

namespace FurkanCAT_23010310022_Odev3;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void OnLoginButtonClicked(object sender, EventArgs e)
    {
        string message = "";
        var res = await FirebaseServis.Login(EmailEntry.Text, PasswordEntry.Text, ref message); // Firebase'de kontrol et ve giriþ yap
        if (res)
        {
            Application.Current.MainPage = new AppShell(); // Giriþ baþarýlý ise ana sayfaya yönlendir
        }
        else
        {
            await DisplayAlertAsync("Login Failed", message, "OK"); // Giriþ baþarýsýz ise hata mesajý göster
        }
    }

    private void OnGotoRegisterButtonClicked(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new Register()); // Kayýt sayfasýna git
    }
}