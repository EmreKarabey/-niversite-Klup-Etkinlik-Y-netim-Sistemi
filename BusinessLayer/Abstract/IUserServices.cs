using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Admin.Concrete;

namespace BusinessLayer.Abstract
{
    public interface IUserServices:IGenericServices<User>
    {
        Task<bool> GirisYap(string kullaniciAdi, string sifre);
    }
}
