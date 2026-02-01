using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface ITrenerClanRepository
    {
        bool Add(int idTrener, int idClan);
        bool Delete(int idTrener, int idClan);
        List<Trener> GetTreneriByIdClana(int idClana);
        List<Clan> GetClanoviByIdTrenera(int idTrenera);
        bool Exists(int idTrener, int idClan);
    }
}
