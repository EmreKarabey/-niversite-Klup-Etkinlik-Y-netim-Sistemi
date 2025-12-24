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
    public class UserManager : IUserServices
    {
        IUser _user;

        public UserManager(IUser user)
        {
            _user = user;
        }
        public void Add(User t)
        {
           _user.Add(t);
        }

        public void Delete(User t)
        {
           _user.Delete(t);
        }

        public Task<User> GetById(string id)
        {
           return _user.GetById(id);   
        }

        public Task<List<User>> GetList()
        {
           return _user.GetList();
        }

        public Task<bool> GirisYap(string kullaniciAdi, string sifre)
        {
            return _user.GirisYap(kullaniciAdi,sifre);
        }

        public void Update(User t)
        {
            _user.Update(t);
        }
    }
}
