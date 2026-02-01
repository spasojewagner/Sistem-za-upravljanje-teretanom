using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IClanarinarBusiness
    {
        ResultWrapper Add(Clanarina clanarina);
        ResultWrapper Update(Clanarina clanarina);
        ResultWrapper Delete(int id);
        Clanarina? Get(int id);
        List<Clanarina> GetAll();
        List<Clanarina> GetByIdClana(int idClana);
        Clanarina? GetAktivnaClanarina(int idClana);
        List<Clanarina> GetIstekleClanarine();
    }
}