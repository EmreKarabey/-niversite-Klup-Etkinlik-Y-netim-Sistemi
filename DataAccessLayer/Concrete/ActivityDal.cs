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
    public class ActivityDal : IActivity
    {
        IFirebaseConfig firebase = new FirebaseConfig
        {
            AuthSecret = "VKiMK9W9z44XjAnooiBz7d3mOxAEkRgHCpG80vf9",
            BasePath = "https://klupetkinliky-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public ActivityDal()
        {
            client = new FireSharp.FirebaseClient(firebase);
        }
        public async void Add(Activity t)
        {
            var response = await client.PushAsync("Activity/", t);

            string newActivityId = response.Result.name;

            t.ActivityID = newActivityId;

            await client.SetAsync($"Activity/{newActivityId}", t);
        }

        public async Task<Activity> GetById(string id)
        {
            var response = await client.GetAsync("Activity/" + id);

            Activity values = (Activity)response.ResultAs<Activity>();

            return values;
        }



        public async void Update(Activity t)
        {
            await client.UpdateAsync("Activity/" + t.ActivityID, t);
        }

        public async Task<List<Activity>> GetList()
        {
            var response = await client.GetAsync("Activity");

            var data = response.ResultAs<Dictionary<string, Activity>>();

            if (data.Values == null) return null;

            return data.Values.ToList();
        }

        public async void Delete(Activity t)
        {
            await client.DeleteAsync("Activity/" + t.ActivityID);
        }
    }
}
