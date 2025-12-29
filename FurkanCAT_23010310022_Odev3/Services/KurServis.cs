using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System;
using System.Text.Json;

namespace FurkanCAT_23010310022_Odev3.Services
{
    using Newtonsoft.Json;

    public class KurServis
    {
        private const string apiUrl = "https://finans.truncgil.com/today.json";

        public static async Task<(string Tarih, List<KurItem> Liste)> GetKurlarAsync()
        {
            using var http = new HttpClient();
            var json = await http.GetStringAsync(apiUrl); // Url'den JSON verisini al
            var dict = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json); // JSON verisini sözlüğe dönüştür

            var liste = new List<KurItem>();
            string tarih = dict["Update_Date"]; //verilerin son güncellendiği tarih

            foreach (var kv in dict)
            {
                if (kv.Key == "Update_Date") continue;

                var obj = kv.Value;
                liste.Add(new KurItem
                {
                    Kur = kv.Key,
                    Alis = obj["Alış"],
                    Satis = obj["Satış"],
                    Degisim = obj["Değişim"]
                });
            }

            return (tarih, liste);
        }
    }
    public class KurItem //Döviz kuru bilgilerini tut
    {
        public string Kur { get; set; }  //Döviz kuru adı
        public string Alis { get; set; } //Döviz kuru alış fiyatı
        public string Satis { get; set; } //Döviz kuru satış fiyatı
        public string Degisim { get; set; } //Döviz kuru değişim yüzdesi
    }

}
