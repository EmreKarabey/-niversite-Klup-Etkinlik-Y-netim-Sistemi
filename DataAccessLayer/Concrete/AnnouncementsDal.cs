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
    public class AnnouncementsDal : IAnnouncements
    {
        IFirebaseConfig firebase = new FirebaseConfig
        {
            AuthSecret = "VKiMK9W9z44XjAnooiBz7d3mOxAEkRgHCpG80vf9",
            BasePath = "https://klupetkinliky-default-rtdb.firebaseio.com/"
        };

        IFirebaseClient client;

        public AnnouncementsDal()
        {
            client = new FireSharp.FirebaseClient(firebase);
        }
        public async void Add(Announcements t)
        {
            var response = await client.PushAsync("Announcements/", t);

            string newAnnouncementId = response.Result.name;

            t.AnnouncementsID = newAnnouncementId;

            await client.SetAsync($"Announcements/{newAnnouncementId}", t);
        }

        public async Task<Announcements> GetById(string id)
        {
            var response = await client.GetAsync("Announcements/" + id);

            Announcements values = (Announcements)response.ResultAs<Announcements>();

            return values;
        }



        public async void Update(Announcements t)
        {
            await client.UpdateAsync("Announcements/" + t.AnnouncementsID, t);
        }

        public async Task<List<Announcements>> GetList()
        {
            var response = await client.GetAsync("Announcements");

            var data = response.ResultAs<Dictionary<string, Announcements>>();

            if (data.Values == null) return null;

            return data.Values.ToList();
        }

        public async void Delete(Announcements t)
        {
            await client.DeleteAsync("Announcements/" + t.AnnouncementsID);
        }
    }
}
