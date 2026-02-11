using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IKorisnikRepository : IRepository<Korisnik>
    {
        Korisnik GetByUsername(string username);
        Korisnik GetByEmail(string email);
        Korisnik GetByRefreshToken(string refreshToken);
    }
}