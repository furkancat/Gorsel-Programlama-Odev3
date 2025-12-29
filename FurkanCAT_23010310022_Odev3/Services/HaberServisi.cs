using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace FurkanCAT_23010310022_Odev3.Services
{
    public class HaberServisi
    {
        public static async Task<string> RSStoJSON(string url)
        {
            HttpClient client = new HttpClient();
            var message = await client.GetAsync(url); //RSS verisini al
            message.EnsureSuccessStatusCode();

            var xmlData = await message.Content.ReadAsStringAsync(); //RSS verisini oku

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(xmlData);
            var jsonData = Newtonsoft.Json.JsonConvert.SerializeXmlNode(xmlDocument); //XML verisini JSON'a dönüştür

            return jsonData;
        }

        public static async Task<List<Item>> GetCategoryNews(NewsCategory category)
        {
            var jsonData = await RSStoJSON(category.Url); //RSS'i JSON'a dönüştür
            Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(jsonData);
            return myDeserializedClass.rss.channel.item;
            
        }
    }
}
