using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class DolazakBusiness : IDolazakBusiness
    {
        private readonly IDolazakRepository _dolazakRepository;
        private readonly IClanRepository _clanRepository;
        private readonly IClanarinaRepository _clanarinaRepository;

        public DolazakBusiness(IDolazakRepository dolazakRepository, IClanRepository clanRepository, IClanarinaRepository clanarinaRepository)
        {
            _dolazakRepository = dolazakRepository;
            _clanRepository = clanRepository;
            _clanarinaRepository = clanarinaRepository;
        }

        public ResultWrapper Add(Dolazak dolazak)
        {
            if (dolazak.ID_Clana <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            var clan = _clanRepository.Get(dolazak.ID_Clana);
            if (clan == null || clan.ID_Clana == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Član ne postoji"
                };
            }

            if (dolazak.ID_Clanarine <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID članarine"
                };
            }

            var clanarina = _clanarinaRepository.Get(dolazak.ID_Clanarine);
            if (clanarina == null || clanarina.ID_Clanarine == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Članarina ne postoji"
                };
            }

            // Provera da li je članarina aktivna
            if (dolazak.Datum < clanarina.Datum_Pocetka || dolazak.Datum > clanarina.Datum_Isteka)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Članarina nije aktivna za ovaj datum"
                };
            }

            try
            {
                bool result = _dolazakRepository.Add(dolazak);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Dolazak je uspešno evidentiran"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri evidenciji dolaska"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = $"Greška: {ex.Message}"
                };
            }
        }

        public ResultWrapper Update(Dolazak dolazak)
        {
            if (dolazak.ID_Dolaska <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID dolaska"
                };
            }

            var existingDolazak = _dolazakRepository.Get(dolazak.ID_Dolaska);
            if (existingDolazak == null || existingDolazak.ID_Dolaska == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Dolazak ne postoji"
                };
            }

            if (dolazak.ID_Clana <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            if (dolazak.ID_Clanarine <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID članarine"
                };
            }

            try
            {
                bool result = _dolazakRepository.Update(dolazak);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Dolazak je uspešno ažuriran"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri ažuriranju dolaska"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = $"Greška: {ex.Message}"
                };
            }
        }

        public ResultWrapper Delete(int id)
        {
            if (id <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID dolaska"
                };
            }

            var existingDolazak = _dolazakRepository.Get(id);
            if (existingDolazak == null || existingDolazak.ID_Dolaska == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Dolazak ne postoji"
                };
            }

            try
            {
                bool result = _dolazakRepository.Delete(id);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Dolazak je uspešno obrisan"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri brisanju dolaska"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = $"Greška: {ex.Message}"
                };
            }
        }

        public Dolazak? Get(int id)
        {
            if (id <= 0)
                return null;

            var dolazak = _dolazakRepository.Get(id);
            return dolazak.ID_Dolaska > 0 ? dolazak : null;
        }

        public List<Dolazak> GetAll()
        {
            return _dolazakRepository.GetAll();
        }

        public List<Dolazak> GetByIdClana(int idClana)
        {
            if (idClana <= 0)
                return new List<Dolazak>();

            return _dolazakRepository.GetByIdClana(idClana);
        }

        public List<Dolazak> GetByDatum(DateTime datum)
        {
            return _dolazakRepository.GetByDatum(datum);
        }

        public Dolazak? GetByQRKod(string qrKod)
        {
            if (string.IsNullOrWhiteSpace(qrKod))
                return null;

            var dolazak = _dolazakRepository.GetByQRKod(qrKod);
            return dolazak.ID_Dolaska > 0 ? dolazak : null;
        }

        public int GetBrojDolazakaZaDanas()
        {
            return _dolazakRepository.GetBrojDolazakaZaDanas();
        }
    }
}