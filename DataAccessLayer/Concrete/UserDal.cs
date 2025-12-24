using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Concrete;
using DataAccessLayer.Abstract;
using FireSharp.Config;
using FireSharp.Interfaces;

namespace DataAccessLayer.Concrete
{
    public class UserDal : IUser
    {
        IFirebaseConfig firebase = new FirebaseConfig
        {
            AuthSecret = "VKiMK9W9z44XjAnooiBz7d3mOxAEkRgHCpG80vf9",
            BasePath = "https://klupetkinliky-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public UserDal()
        {
            client = new FireSharp.FirebaseClient(firebase);
        }
        public async void Add(User t)
        {

            var response = await client.PushAsync("User/", t);

            string newUserId = response.Result.name;

            t.UserID = newUserId;

            await client.SetAsync($"User/{newUserId}", t);
        }

        public async Task<User> GetById(string id)
        {
            var response = await client.GetAsync("User/" + id);

            User values = (User)response.ResultAs<User>();

            return values;
        }

        public async Task<bool> GirisYap(string kullaniciAdi, string sifre)
        {
            // client nesnesini kullanın (IFirebaseClient türünde)
            var response = await client.GetAsync("User");

            // Veriyi Dictionary'ye dönüştürün, anahtarlar Firebase ID'leridir
            if (response.Body == "null")
            {
                return false; // Veri yoksa False dön
            }

            // Firebase'den gelen veriyi Dictionary<FirebaseID, Ogrenci> formatına dönüştürün
            var tumUserDictionary = response.ResultAs<Dictionary<string, User>>();


            var tumUser = tumUserDictionary.Values.ToList();


            foreach (var user in tumUser)
            {
                if (user.UserName== kullaniciAdi && user.Password == sifre)
                {
                    return true;
                }
            }

            return false;
        }

        public async void Update(User t)
        {
            await client.UpdateAsync("User/" + t.UserID, t);
        }

        public async Task<List<User>> GetList()
        {
            var response = await client.GetAsync("User");

            var data = response.ResultAs<Dictionary<string, User>>();

            return data.Values.ToList();
        }

        public async void Delete(User t)
        {
            await client.DeleteAsync("User/" + t.UserID);
        }
    }
}
