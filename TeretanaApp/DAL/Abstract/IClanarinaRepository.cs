using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IClanarinaRepository : IRepository<Clanarina>
    {
        List<Clanarina> GetByIdClana(int idClana);
        Clanarina GetAktivnaClanarina(int idClana);
        List<Clanarina> GetIstekleClanarine();
    }
}