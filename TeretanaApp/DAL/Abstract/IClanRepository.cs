using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IClanRepository : IRepository<Clan>
    {
        Clan GetByEmail(string email);
        List<Clan> GetClanoviByDatumRodjenja(DateTime datum);
    }
}