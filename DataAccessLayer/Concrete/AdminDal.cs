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
    public class AdminDal:IAdmin
    {
        IFirebaseConfig firebase = new FirebaseConfig
        {
            AuthSecret = "VKiMK9W9z44XjAnooiBz7d3mOxAEkRgHCpG80vf9",
            BasePath = "https://klupetkinliky-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public AdminDal()
        {
            client = new FireSharp.FirebaseClient(firebase);
        }
        public async void Add(Admin.Concrete.Admin t)
        {
            var response = await client.PushAsync("Admin/", t);

            string newAdminId = response.Result.name;

            t.AdminID = newAdminId;

            await client.SetAsync($"Admin/{newAdminId}", t);
        }

        public async Task<Admin.Concrete.Admin> GetById(string id)
        {
            var response = await client.GetAsync("Admin/" + id);

            Admin.Concrete.Admin values = (Admin.Concrete.Admin)response.ResultAs<Admin.Concrete.Admin>();

            return values;
        }

        public async Task<bool> GirisYap(string kullaniciAdi, string sifre)
        {
            // client nesnesini kullanın (IFirebaseClient türünde)
            var response = await client.GetAsync("Admin");

            // Veriyi Dictionary'ye dönüştürün, anahtarlar Firebase ID'leridir
            if (response.Body == "null")
            {
                return false; // Veri yoksa False dön
            }

            // Firebase'den gelen veriyi Dictionary<FirebaseID, Ogrenci> formatına dönüştürün
            var tumUserDictionary = response.ResultAs<Dictionary<string, Admin.Concrete.Admin>>();


            var tumAdmin = tumUserDictionary.Values.ToList();


            foreach (var user in tumAdmin)
            {
                if (user.Name == kullaniciAdi && user.Password == sifre)
                {
                    return true;
                }
            }

            return false;
        }

        public async void Update(Admin.Concrete.Admin t)
        {
            await client.UpdateAsync("Admin/" + t.AdminID, t);
        }

        public async Task<List<Admin.Concrete.Admin>> GetList()
        {
            var response = await client.GetAsync("Admin");

            var data = response.ResultAs<Dictionary<string, Admin.Concrete.Admin>>();

            return data.Values.ToList();
        }

        public async void Delete(Admin.Concrete.Admin t)
        {
            await client.DeleteAsync("Admin/" + t.AdminID);
        }
    }
}
