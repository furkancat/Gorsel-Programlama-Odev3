namespace FurkanCAT_23010310022_Odev3;

public partial class HaberDetaylari : ContentPage
{
    Item News;
    public HaberDetaylari(Item haberler)
	{
		InitializeComponent();
        haberDetay.Source = haberler.link; //WebView'e haberin linkini yükle
        this.Title = haberler.title; //Sayfa baþlýðýný haberin baþlýðý yap
        this.News = haberler;
    }

    private void paylas(object sender, EventArgs e)
    {
        Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = News.link,
            Text = News.title
        });
    }
}