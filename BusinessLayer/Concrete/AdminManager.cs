using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;

namespace BusinessLayer.Concrete
{
    public class AdminManager : IAdminServices
    {
        IAdmin _admin;

        public AdminManager(IAdmin admin)
        {
            _admin = admin;
        }
        public void Add(Admin.Concrete.Admin t)
        {
           _admin.Add(t);
        }

        public void Delete(Admin.Concrete.Admin t)
        {
            _admin.Delete(t);
        }

        public Task<Admin.Concrete.Admin> GetById(string id)
        {
           return _admin.GetById(id);
        }

        public Task<List<Admin.Concrete.Admin>> GetList()
        {
            return _admin.GetList();
        }

        public Task<bool> GirisYap(string kullaniciAdi, string sifre)
        {
            return _admin.GirisYap(kullaniciAdi, sifre);
        }

        public void Update(Admin.Concrete.Admin t)
        {
            _admin.Update(t);
        }
    }
}
