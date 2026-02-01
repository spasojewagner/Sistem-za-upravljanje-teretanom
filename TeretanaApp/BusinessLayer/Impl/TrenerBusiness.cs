using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class TrenerBusiness : ITrenerBusiness
    {
        private readonly ITrenerRepository _trenerRepository;

        public TrenerBusiness(ITrenerRepository trenerRepository)
        {
            _trenerRepository = trenerRepository;
        }

        public ResultWrapper Add(Trener trener)
        {
            if (string.IsNullOrWhiteSpace(trener.Ime_Prezime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Ime i prezime su obavezni"
                };
            }

            if (!string.IsNullOrWhiteSpace(trener.Email))
            {
                var existingTrener = _trenerRepository.GetByEmail(trener.Email);
                if (existingTrener != null && existingTrener.ID_Trainer > 0)
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Trener sa ovim email-om već postoji"
                    };
                }
            }

            try
            {
                bool result = _trenerRepository.Add(trener);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Trener je uspešno dodat"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri dodavanju trenera"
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

        public ResultWrapper Update(Trener trener)
        {
            if (trener.ID_Trainer <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID trenera"
                };
            }

            var existingTrener = _trenerRepository.Get(trener.ID_Trainer);
            if (existingTrener == null || existingTrener.ID_Trainer == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Trener ne postoji"
                };
            }

            if (string.IsNullOrWhiteSpace(trener.Ime_Prezime))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Ime i prezime su obavezni"
                };
            }

            try
            {
                bool result = _trenerRepository.Update(trener);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Trener je uspešno ažuriran"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri ažuriranju trenera"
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
                    Message = "Nevažeći ID trenera"
                };
            }

            var existingTrener = _trenerRepository.Get(id);
            if (existingTrener == null || existingTrener.ID_Trainer == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Trener ne postoji"
                };
            }

            try
            {
                bool result = _trenerRepository.Delete(id);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Trener je uspešno obrisan"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri brisanju trenera"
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

        public Trener? Get(int id)
        {
            if (id <= 0)
                return null;

            var trener = _trenerRepository.Get(id);
            return trener.ID_Trainer > 0 ? trener : null;
        }

        public List<Trener> GetAll()
        {
            return _trenerRepository.GetAll();
        }

        public List<Trener> GetTreneriBySpecijalizacija(string specijalizacija)
        {
            if (string.IsNullOrWhiteSpace(specijalizacija))
                return new List<Trener>();

            return _trenerRepository.GetTreneriBySpecijalizacija(specijalizacija);
        }

        public Trener? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var trener = _trenerRepository.GetByEmail(email);
            return trener.ID_Trainer > 0 ? trener : null;
        }
    }
}