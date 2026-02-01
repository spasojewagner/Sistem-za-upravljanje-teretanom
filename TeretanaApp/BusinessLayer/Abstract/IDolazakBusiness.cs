using Core.Result;
using Entities;

namespace BusinessLayer.Abstract
{
    public interface IDolazakBusiness
    {
        ResultWrapper Add(Dolazak dolazak);
        ResultWrapper Update(Dolazak dolazak);
        ResultWrapper Delete(int id);
        Dolazak? Get(int id);
        List<Dolazak> GetAll();
        List<Dolazak> GetByIdClana(int idClana);
        List<Dolazak> GetByDatum(DateTime datum);
        Dolazak? GetByQRKod(string qrKod);
        int GetBrojDolazakaZaDanas();
    }
}