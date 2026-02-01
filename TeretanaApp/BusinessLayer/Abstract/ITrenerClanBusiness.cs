using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface ITrenerClanBusiness
    {
        ResultWrapper Add(int idTrener, int idClan);
        ResultWrapper Delete(int idTrener, int idClan);
        List<Trener> GetTreneriByIdClana(int idClana);
        List<Clan> GetClanoviByIdTrenera(int idTrenera);
        bool Exists(int idTrener, int idClan);
    }
}