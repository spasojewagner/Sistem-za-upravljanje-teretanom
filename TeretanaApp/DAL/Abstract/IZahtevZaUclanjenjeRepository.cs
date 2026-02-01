using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IZahtevZaUclanjenjeRepository : IRepository<ZahtevZaUclanjenje>
    {
        List<ZahtevZaUclanjenje> GetByIdRadnika(int idRadnika);
        List<ZahtevZaUclanjenje> GetByDatumUpisa(DateTime datum);
    }
}