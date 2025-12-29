using Microsoft.Extensions.DependencyInjection;

namespace FurkanCAT_23010310022_Odev3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            App.Current.UserAppTheme = AppTheme.Light; //Varsayılan tema açık tema
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //return new Window(new AppShell());
            return new Window(new Login()); //Uygulama açıldığında en başta Login sayfasını göster
        }
    }
}