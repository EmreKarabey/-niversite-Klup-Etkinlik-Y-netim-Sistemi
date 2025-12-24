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
    public class UserClubManager : IUserClubServices
    {
        IUserClub _user;

        public UserClubManager(IUserClub user)
        {
            _user = user;
        }
        public void Add(UserClub t)
        {
            _user.Add(t);
        }

        public void Delete(UserClub t)
        {
            _user.Delete(t);
        }

        public Task<UserClub> GetById(string id)
        {
            return _user.GetById(id);
        }

        public Task<List<UserClub>> GetList()
        {
            return _user.GetList();
        }

        
        public void Update(UserClub t)
        {
            _user.Update(t);
        }
    }
}
