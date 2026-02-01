using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class ClanarinarBusiness : IClanarinarBusiness
    {
        private readonly IClanarinaRepository _clanarinaRepository;
        private readonly IClanRepository _clanRepository;

        public ClanarinarBusiness(IClanarinaRepository clanarinaRepository, IClanRepository clanRepository)
        {
            _clanarinaRepository = clanarinaRepository;
            _clanRepository = clanRepository;
        }

        public ResultWrapper Add(Clanarina clanarina)
        {
            if (clanarina.ID_Clana <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            var clan = _clanRepository.Get(clanarina.ID_Clana);
            if (clan == null || clan.ID_Clana == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Član ne postoji"
                };
            }

            if (string.IsNullOrWhiteSpace(clanarina.Tip))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Tip članarine je obavezan"
                };
            }

            if (clanarina.Duzina <= 0 || clanarina.Duzina > 365)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Dužina članarine mora biti između 1 i 365 dana"
                };
            }

            if (clanarina.Datum_Isteka <= clanarina.Datum_Pocetka)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Datum isteka mora biti posle datuma početka"
                };
            }

            try
            {
                bool result = _clanarinaRepository.Add(clanarina);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Članarina je uspešno dodata"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri dodavanju članarine"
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

        public ResultWrapper Update(Clanarina clanarina)
        {
            if (clanarina.ID_Clanarine <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID članarine"
                };
            }

            var existingClanarina = _clanarinaRepository.Get(clanarina.ID_Clanarine);
            if (existingClanarina == null || existingClanarina.ID_Clanarine == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Članarina ne postoji"
                };
            }

            if (clanarina.ID_Clana <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            if (string.IsNullOrWhiteSpace(clanarina.Tip))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Tip članarine je obavezan"
                };
            }

            if (clanarina.Duzina <= 0 || clanarina.Duzina > 365)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Dužina članarine mora biti između 1 i 365 dana"
                };
            }

            try
            {
                bool result = _clanarinaRepository.Update(clanarina);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Članarina je uspešno ažurirana"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri ažuriranju članarine"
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
                    Message = "Nevažeći ID članarine"
                };
            }

            var existingClanarina = _clanarinaRepository.Get(id);
            if (existingClanarina == null || existingClanarina.ID_Clanarine == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Članarina ne postoji"
                };
            }

            try
            {
                bool result = _clanarinaRepository.Delete(id);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Članarina je uspešno obrisana"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri brisanju članarine"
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

        public Clanarina? Get(int id)
        {
            if (id <= 0)
                return null;

            var clanarina = _clanarinaRepository.Get(id);
            return clanarina.ID_Clanarine > 0 ? clanarina : null;
        }

        public List<Clanarina> GetAll()
        {
            return _clanarinaRepository.GetAll();
        }

        public List<Clanarina> GetByIdClana(int idClana)
        {
            if (idClana <= 0)
                return new List<Clanarina>();

            return _clanarinaRepository.GetByIdClana(idClana);
        }

        public Clanarina? GetAktivnaClanarina(int idClana)
        {
            if (idClana <= 0)
                return null;

            var clanarina = _clanarinaRepository.GetAktivnaClanarina(idClana);
            return clanarina.ID_Clanarine > 0 ? clanarina : null;
        }

        public List<Clanarina> GetIstekleClanarine()
        {
            return _clanarinaRepository.GetIstekleClanarine();
        }
    }
}