using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IRadnikBusiness
    {
        ResultWrapper Add(Radnik radnik);
        ResultWrapper Update(Radnik radnik);
        ResultWrapper Delete(int id);
        Radnik? Get(int id);
        List<Radnik> GetAll();
        Radnik? GetByEmail(string email);
    }
}