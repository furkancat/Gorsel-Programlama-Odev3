namespace FurkanCAT_23010310022_Odev3;

public partial class Ayarlar : ContentPage
{
    public Ayarlar()
    {
        InitializeComponent();
        temaSwitch.IsToggled = App.Current.UserAppTheme == AppTheme.Dark; //Switch'in durumu temaya göre ayarlanýr
    }

    private void temaSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        App.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light; //Açýk ise koyu tema, kapalý ise açýk tema
    }
}