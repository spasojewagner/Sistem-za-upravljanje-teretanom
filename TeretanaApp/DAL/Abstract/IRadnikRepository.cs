using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IRadnikRepository : IRepository<Radnik>
    {
        Radnik GetByEmail(string email);
    }
}