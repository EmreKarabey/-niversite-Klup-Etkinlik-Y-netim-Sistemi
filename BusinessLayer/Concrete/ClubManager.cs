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
    public class ClubManager : IClubServices
    {
        IClub _club;

        public ClubManager(IClub club)
        {
            _club = club;
        }
        public void Add(Club t)
        {
            _club.Add(t);
        }

        public void Delete(Club t)
        {
            _club.Delete(t);
        }

        public Task<Club> GetById(string id)
        {
            return _club.GetById(id);
        }

        public Task<List<Club>> GetList()
        {
            return _club.GetList();
        }

       

        public void Update(Club t)
        {
            _club.Update(t);
        }
    }
}
