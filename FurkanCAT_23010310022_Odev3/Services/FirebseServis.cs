using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Text;

namespace FurkanCAT_23010310022_Odev3.Services
{
    internal static class FirebaseServis
    {
        static string projectId = "gorsel-programlama-cc482";
        static string apiKey = "AIzaSyDeQITnziZuMVZZPFeaxnCZYpPvJTKZ338";
        static string authDomain = "gorsel-programlama-cc482.firebaseapp.com";

        static FirebaseAuthConfig config = new FirebaseAuthConfig()
        {
            ApiKey = apiKey,
            AuthDomain = authDomain,
            Providers = new FirebaseAuthProvider[] { new EmailProvider() }
        };

        public static Task<bool> Register(string username, string email, string password, ref string message)
        {
            message = "";
            try
            {

                var client = new FirebaseAuthClient(config); //firebase auth istemcisi oluştur
                var res = client.CreateUserWithEmailAndPasswordAsync(email, password, username); //kullanıcıyı firebase'e kayıt et

                return Task.FromResult(res.Result.User != null ? true : false); //kayıt başarılı mı?
            }
            catch (Exception ex)
            {
                message = ex.Message; //hata mesajı
            }
            return Task.FromResult(false); //kayıt başarısız
        }

        public static Task<bool> Login(string email, string password, ref string message)
        {
            message = "";
            try
            {
                var client = new FirebaseAuthClient(config); //firebase auth istemcisi oluştur
                var res = client.SignInWithEmailAndPasswordAsync(email, password); //kullanıcı firebase'e giriş yapar

                return Task.FromResult(res.Result?.User != null ? true : false); //giriş başarılı mı?
            }
            catch (Exception ex)
            {
                message = ex.Message;//hata mesajı
            }
            return Task.FromResult(false);//giriş başarısız
        }

        const string ConnectionString = "https://gorsel-programlama-cc482-default-rtdb.firebaseio.com/";
        static FirebaseClient firebaseClient = new FirebaseClient(ConnectionString);

        public static bool YapilacakEkle(ToDoItem item, ref string message)
        {
            message = "";
            if (item == null)
            {
                message = "ToDo item cannot be null."; //ToDo öğesi null ise hata ver
                return false;
            }
            else
            {
                firebaseClient.Child($"todos/{item.Id}").PutAsync(item).Wait(); //firebas'e ekle
                return true;
            }

        }
        public static async Task DeleteAsync(string id)
        {
            await firebaseClient.Child($"todos/{id}").DeleteAsync(); //firebas'den sil
        }

        public static async Task UpdateAsync(ToDoItem item) //güncelle
        {
            if (item == null || string.IsNullOrEmpty(item.Id))
                throw new ArgumentException("Geçersiz görev"); //ToDo öğesi geçersiz ise hata ver

            await firebaseClient.Child($"todos/{item.Id}").PutAsync(item); //firebas'de güncelle
        }

        public static async Task<List<ToDoItem>> GetAllAsync()
        {
            var result = await firebaseClient.Child("todos").OnceAsync<ToDoItem>(); //tüm ToDo öğelerini al
            var list = new List<ToDoItem>();

            foreach (var item in result)
            {
                var todo = item.Object;
                todo.Id = item.Key; // Firebase'den gelen key'i Id olarak ata
                list.Add(todo);
            }

            return list;
        }

    }
}
