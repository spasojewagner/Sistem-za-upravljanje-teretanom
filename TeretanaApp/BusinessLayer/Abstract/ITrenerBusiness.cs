using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface ITrenerBusiness
    {
        ResultWrapper Add(Trener trener);
        ResultWrapper Update(Trener trener);
        ResultWrapper Delete(int id);
        Trener? Get(int id);
        List<Trener> GetAll();
        List<Trener> GetTreneriBySpecijalizacija(string specijalizacija);
        Trener? GetByEmail(string email);
    }
}