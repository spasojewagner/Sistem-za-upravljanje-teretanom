using Core.Interface;
using Entities;

namespace DAL.Abstract
{
    public interface IDolazakRepository : IRepository<Dolazak>
    {
        List<Dolazak> GetByIdClana(int idClana);
        List<Dolazak> GetByDatum(DateTime datum);
        Dolazak GetByQRKod(string qrKod);
        int GetBrojDolazakaZaDanas();
    }
}