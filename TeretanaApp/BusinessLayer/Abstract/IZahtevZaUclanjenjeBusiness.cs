using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IZahtevZaUclanjenjeBusiness
    {
        ResultWrapper Add(ZahtevZaUclanjenje zahtev);
        ResultWrapper Update(ZahtevZaUclanjenje zahtev);
        ResultWrapper Delete(int id);
        ZahtevZaUclanjenje? Get(int id);
        List<ZahtevZaUclanjenje> GetAll();
        List<ZahtevZaUclanjenje> GetByIdRadnika(int idRadnika);
        List<ZahtevZaUclanjenje> GetByDatumUpisa(DateTime datum);
    }
}