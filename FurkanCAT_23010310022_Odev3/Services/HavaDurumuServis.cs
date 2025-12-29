using System;
using System.Collections.Generic;
using System.Text;

namespace FurkanCAT_23010310022_Odev3.Services
{
    internal static class HavaDurumuServis
    {
        public static string sehirAdiDuzelt(string sehirAdi)
        {
            sehirAdi = sehirAdi.ToUpper();
            //Türkçe karakterleri İngilizce karakterlere dönüştür, önce büyük harflere dönüştürüldüğü için küçük harflerin dönüşümü yapılmadı
            sehirAdi = sehirAdi.Replace("Ç", "C");
            sehirAdi = sehirAdi.Replace("Ö", "O");
            sehirAdi = sehirAdi.Replace("Ş", "S");
            sehirAdi = sehirAdi.Replace("İ", "I");
            sehirAdi = sehirAdi.Replace("Ü", "U");
            sehirAdi = sehirAdi.Replace("Ğ", "G");

            if(sehirAdi == "KAHRAMANMARAS") //Kahramanmaraş, K.MARAS yazılması gerektiği için dönüştürüldü
                sehirAdi = "K.MARAS";
            else if (sehirAdi == "AFYON")
                sehirAdi = "AFYONKARAHISAR";

            return sehirAdi;
        }

        public static string HavaDurumuBugun(string sehir)
        {
            string bugunUrl = $"http://www.mgm.gov.tr/sunum/sondurum-show-2.aspx?m={sehir}&rC=111&rZ=fff"; //Günlük hava durumu URL'si

            return bugunUrl;
        }

        public static string HavaDurumu5Gun(string sehir)
        {
            string besgunUrl = $"https://www.mgm.gov.tr/sunum/tahmin-show-2.aspx?m={sehir}&basla=1&bitir=5&rC=111&rZ=fff"; //5 günlük hava durumu URL'si
            return besgunUrl;
        }
    }

    public class Sehir
    {
        public string sehirAdi { get; set; }

        public string bugunUrl => HavaDurumuServis.HavaDurumuBugun(HavaDurumuServis.sehirAdiDuzelt(sehirAdi));

        public string besgunUrl => HavaDurumuServis.HavaDurumu5Gun(HavaDurumuServis.sehirAdiDuzelt(sehirAdi));
    }
}
