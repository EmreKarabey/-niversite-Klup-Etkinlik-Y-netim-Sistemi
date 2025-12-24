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
    public class UserClubDal : IUserClub
    {
        IFirebaseConfig firebase = new FirebaseConfig
        {
            AuthSecret = "VKiMK9W9z44XjAnooiBz7d3mOxAEkRgHCpG80vf9",
            BasePath = "https://klupetkinliky-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public UserClubDal()
        {
            client = new FireSharp.FirebaseClient(firebase);
        }
        public async void Add(UserClub t)
        {
            var response = await client.PushAsync("UserClub/", t);

            string newUserClubId = response.Result.name;

            t.UserClubId = newUserClubId;

            await client.SetAsync($"UserClub/{newUserClubId}", t);
        }

        public async Task<UserClub> GetById(string id)
        {
            var response = await client.GetAsync("UserClub/" + id);

            UserClub values = (UserClub)response.ResultAs<UserClub>();

            return values;
        }



        public async void Update(UserClub t)
        {
            await client.UpdateAsync("UserClub/" + t.UserClubId, t);
        }

        public async Task<List<UserClub>> GetList()
        {
            var response = await client.GetAsync("UserClub");

            var data = response.ResultAs<Dictionary<string, UserClub>>();

            if (data.Values == null) return null;

            return data.Values.ToList();
        }

        public async void Delete(UserClub t)
        {
            await client.DeleteAsync("UserClub/" + t.UserClubId);
        }
    }
}
