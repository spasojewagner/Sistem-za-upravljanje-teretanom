using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class ClanBusiness : IClanBusiness
    {
        private readonly IClanRepository _clanRepository;

        public ClanBusiness(IClanRepository clanRepository)
        {
            _clanRepository = clanRepository;
        }

        public ResultWrapper Add(Clan clan)
        {
            if (string.IsNullOrWhiteSpace(clan.Ime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Ime je obavezno"
                };
            }

            if (string.IsNullOrWhiteSpace(clan.Prezime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Prezime je obavezno"
                };
            }

            if (!string.IsNullOrWhiteSpace(clan.Email))
            {
                var existingClan = _clanRepository.GetByEmail(clan.Email);
                if (existingClan != null && existingClan.ID_Clana > 0)
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Član sa ovim email-om već postoji"
                    };
                }
            }

            try
            {
                bool result = _clanRepository.Add(clan);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Član je uspešno dodat"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri dodavanju člana"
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

        public ResultWrapper Update(Clan clan)
        {
            if (clan.ID_Clana <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            var existingClan = _clanRepository.Get(clan.ID_Clana);
            if (existingClan == null || existingClan.ID_Clana == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Član ne postoji"
                };
            }

            if (string.IsNullOrWhiteSpace(clan.Ime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Ime je obavezno"
                };
            }

            if (string.IsNullOrWhiteSpace(clan.Prezime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Prezime je obavezno"
                };
            }

            try
            {
                bool result = _clanRepository.Update(clan);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Član je uspešno ažuriran"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri ažuriranju člana"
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
                    Message = "Nevažeći ID člana"
                };
            }

            var existingClan = _clanRepository.Get(id);
            if (existingClan == null || existingClan.ID_Clana == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Član ne postoji"
                };
            }

            try
            {
                bool result = _clanRepository.Delete(id);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Član je uspešno obrisan"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri brisanju člana"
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

        public Clan? Get(int id)
        {
            if (id <= 0)
                return null;

            var clan = _clanRepository.Get(id);
            return clan.ID_Clana > 0 ? clan : null;
        }

        public List<Clan> GetAll()
        {
            return _clanRepository.GetAll();
        }

        public Clan? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var clan = _clanRepository.GetByEmail(email);
            return clan.ID_Clana > 0 ? clan : null;
        }

        public List<Clan> GetClanoviByDatumRodjenja(DateTime datum)
        {
            return _clanRepository.GetClanoviByDatumRodjenja(datum);
        }
    }
}