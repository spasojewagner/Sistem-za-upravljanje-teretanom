using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class RadnikBusiness : IRadnikBusiness
    {
        private readonly IRadnikRepository _radnikRepository;

        public RadnikBusiness(IRadnikRepository radnikRepository)
        {
            _radnikRepository = radnikRepository;
        }

        public ResultWrapper Add(Radnik radnik)
        {
            if (string.IsNullOrWhiteSpace(radnik.Ime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Ime je obavezno"
                };
            }

            if (string.IsNullOrWhiteSpace(radnik.Prezime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Prezime je obavezno"
                };
            }

            if (!string.IsNullOrWhiteSpace(radnik.Email))
            {
                var existingRadnik = _radnikRepository.GetByEmail(radnik.Email);
                if (existingRadnik != null && existingRadnik.ID_Radnika > 0)
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Radnik sa ovim email-om već postoji"
                    };
                }
            }

            try
            {
                bool result = _radnikRepository.Add(radnik);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Radnik je uspešno dodat"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri dodavanju radnika"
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

        public ResultWrapper Update(Radnik radnik)
        {
            if (radnik.ID_Radnika <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID radnika"
                };
            }

            var existingRadnik = _radnikRepository.Get(radnik.ID_Radnika);
            if (existingRadnik == null || existingRadnik.ID_Radnika == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Radnik ne postoji"
                };
            }

            if (string.IsNullOrWhiteSpace(radnik.Ime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Ime je obavezno"
                };
            }

            if (string.IsNullOrWhiteSpace(radnik.Prezime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Prezime je obavezno"
                };
            }

            try
            {
                bool result = _radnikRepository.Update(radnik);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Radnik je uspešno ažuriran"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri ažuriranju radnika"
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
                    Message = "Nevažeći ID radnika"
                };
            }

            var existingRadnik = _radnikRepository.Get(id);
            if (existingRadnik == null || existingRadnik.ID_Radnika == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Radnik ne postoji"
                };
            }

            try
            {
                bool result = _radnikRepository.Delete(id);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Radnik je uspešno obrisan"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri brisanju radnika"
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

        public Radnik? Get(int id)
        {
            if (id <= 0)
                return null;

            var radnik = _radnikRepository.Get(id);
            return radnik.ID_Radnika > 0 ? radnik : null;
        }

        public List<Radnik> GetAll()
        {
            return _radnikRepository.GetAll();
        }

        public Radnik? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var radnik = _radnikRepository.GetByEmail(email);
            return radnik.ID_Radnika > 0 ? radnik : null;
        }
    }
}