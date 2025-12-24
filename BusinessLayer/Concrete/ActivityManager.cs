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
    public class ActivityManager : IActivityServices
    {
        IActivity _activity;

        public ActivityManager(IActivity activity)
        {
            _activity = activity;
        }
        public void Add(Activity t)
        {
            _activity.Add(t);
        }

        public void Delete(Activity t)
        {
            _activity.Delete(t);
        }

        public Task<Activity> GetById(string id)
        {
            return _activity.GetById(id);
        }

        public Task<List<Activity>> GetList()
        {
            return _activity.GetList();
        }



        public void Update(Activity t)
        {
            _activity.Update(t);
        }
    }
}
