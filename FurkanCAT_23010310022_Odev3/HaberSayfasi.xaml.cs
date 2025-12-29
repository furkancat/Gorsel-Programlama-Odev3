using FurkanCAT_23010310022_Odev3.Services;
using System.Collections.ObjectModel;

namespace FurkanCAT_23010310022_Odev3;

public partial class HaberSayfasi : ContentPage
{
	public HaberSayfasi()
	{
		InitializeComponent();
		lstCategory.ItemsSource = NewsCategories;
	}

	ObservableCollection<NewsCategory> NewsCategories => new()
	{
		new NewsCategory("Manþet", url:"https://www.trthaber.com/manset_articles.rss"),
		new NewsCategory("Son Dakika", url:"https://www.trthaber.com/sondakika_articles.rss"),
		new NewsCategory("Gündem", url:"https://www.trthaber.com/gundem_articles.rss"),
		new NewsCategory("Ekonomi", url:"https://www.trthaber.com/ekonomi_articles.rss"),
		new NewsCategory("Spor", url:"https://www.trthaber.com/spor_articles.rss")
	};

    private async void HaberleriGetir(object sender, EventArgs e) // Haberleri kategoriye göre getir
    {
		var category = (sender as Button).CommandParameter as NewsCategory;
		var haberler = await HaberServisi.GetCategoryNews(category);

        lstHaberler.ItemsSource = haberler;
    }

    private void HaberDetaylariAc(object sender, SelectionChangedEventArgs e)
    {
        var news = lstHaberler.SelectedItem as Item;
        HaberDetaylari page = new HaberDetaylari(news);

        Navigation.PushAsync(page); //Haberin detay sayfasýna git
    }
}