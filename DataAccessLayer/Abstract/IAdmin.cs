using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Concrete;

namespace DataAccessLayer.Abstract
{
    public interface IAdmin : IGeneric<Admin.Concrete.Admin>
    {
        Task<bool> GirisYap(string kullaniciAdi, string sifre);
    }
}
