using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Concrete;
using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;

namespace BusinessLayer.Concrete
{
    public class AnnouncementsManager : IAnnouncementsServices
    {
        IAnnouncements _Announcements;

        public AnnouncementsManager(IAnnouncements Announcements)
        {
            _Announcements = Announcements;
        }
        public void Add(Announcements t)
        {
            _Announcements.Add(t);
        }

        public void Delete(Announcements t)
        {
            _Announcements.Delete(t);
        }

        public Task<Announcements> GetById(string id)
        {
            return _Announcements.GetById(id);
        }

        public Task<List<Announcements>> GetList()
        {
            return _Announcements.GetList();
        }



        public void Update(Announcements t)
        {
            _Announcements.Update(t);
        }
    }
}
