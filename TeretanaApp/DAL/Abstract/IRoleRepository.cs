using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IRoleRepository : IRepository<Role>
    {
        Role GetByNaziv(string naziv);
    }
}