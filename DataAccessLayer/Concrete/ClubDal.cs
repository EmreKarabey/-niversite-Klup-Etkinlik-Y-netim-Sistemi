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
    public class ClubDal:IClub
    {

        IFirebaseConfig firebase = new FirebaseConfig
        {
            AuthSecret = "VKiMK9W9z44XjAnooiBz7d3mOxAEkRgHCpG80vf9",
            BasePath = "https://klupetkinliky-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public ClubDal()
        {
            client = new FireSharp.FirebaseClient(firebase);
        }
        public async void Add(Club t)
        {
            var response = await client.PushAsync("Club/", t);

            string newClubId = response.Result.name;

            t.ClubId = newClubId;

            await client.SetAsync($"Club/{newClubId}", t);
        }

        public async Task<Club> GetById(string id)
        {
            var response = await client.GetAsync("Club/" + id);

            Club values = (Club)response.ResultAs<Club>();

            return values;
        }



        public async void Update(Club t)
        {
            await client.UpdateAsync("Club/" + t.ClubId, t);
        }

        public async Task<List<Club>> GetList()
        {
            var response = await client.GetAsync("Club");

            var data = response.ResultAs<Dictionary<string, Club>>();

            if (data.Values == null) return null;

            return data.Values.ToList();
        }

        public async void Delete(Club t)
        {
            await client.DeleteAsync("Club/" + t.ClubId);
        }
    }
}
