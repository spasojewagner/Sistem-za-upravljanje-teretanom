using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface ITrenerRepository : IRepository<Trener>
    {
        List<Trener> GetTreneriBySpecijalizacija(string specijalizacija);
        Trener GetByEmail(string email);
    }
}
