using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IClanBusiness
    {
        ResultWrapper Add(Clan clan);
        ResultWrapper Update(Clan clan);
        ResultWrapper Delete(int id);
        Clan? Get(int id);
        List<Clan> GetAll();
        Clan? GetByEmail(string email);
        List<Clan> GetClanoviByDatumRodjenja(DateTime datum);
    }
}