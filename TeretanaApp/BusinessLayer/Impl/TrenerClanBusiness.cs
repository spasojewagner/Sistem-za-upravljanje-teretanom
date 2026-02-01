using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class TrenerClanBusiness : ITrenerClanBusiness
    {
        private readonly ITrenerClanRepository _trenerClanRepository;
        private readonly ITrenerRepository _trenerRepository;
        private readonly IClanRepository _clanRepository;

        public TrenerClanBusiness(ITrenerClanRepository trenerClanRepository, ITrenerRepository trenerRepository, IClanRepository clanRepository)
        {
            _trenerClanRepository = trenerClanRepository;
            _trenerRepository = trenerRepository;
            _clanRepository = clanRepository;
        }

        public ResultWrapper Add(int idTrener, int idClan)
        {
            if (idTrener <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID trenera"
                };
            }

            if (idClan <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            var trener = _trenerRepository.Get(idTrener);
            if (trener == null || trener.ID_Trainer == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Trener ne postoji"
                };
            }

            var clan = _clanRepository.Get(idClan);
            if (clan == null || clan.ID_Clana == 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Član ne postoji"
                };
            }

            // Provera da li veza već postoji
            if (_trenerClanRepository.Exists(idTrener, idClan))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Veza između trenera i člana već postoji"
                };
            }

            try
            {
                bool result = _trenerClanRepository.Add(idTrener, idClan);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Član je uspešno dodeljen treneru"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri dodavanju veze"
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

        public ResultWrapper Delete(int idTrener, int idClan)
        {
            if (idTrener <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID trenera"
                };
            }

            if (idClan <= 0)
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Nevažeći ID člana"
                };
            }

            // Provera da li veza postoji
            if (!_trenerClanRepository.Exists(idTrener, idClan))
            {
                return new ResultWrapper
                {
                    Status = false,
                    Message = "Veza između trenera i člana ne postoji"
                };
            }

            try
            {
                bool result = _trenerClanRepository.Delete(idTrener, idClan);
                if (result)
                {
                    return new ResultWrapper
                    {
                        Status = true,
                        Message = "Veza je uspešno obrisana"
                    };
                }
                else
                {
                    return new ResultWrapper
                    {
                        Status = false,
                        Message = "Greška pri brisanju veze"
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

        public List<Trener> GetTreneriByIdClana(int idClana)
        {
            if (idClana <= 0)
                return new List<Trener>();

            return _trenerClanRepository.GetTreneriByIdClana(idClana);
        }

        public List<Clan> GetClanoviByIdTrenera(int idTrenera)
        {
            if (idTrenera <= 0)
                return new List<Clan>();

            return _trenerClanRepository.GetClanoviByIdTrenera(idTrenera);
        }

        public bool Exists(int idTrener, int idClan)
        {
            if (idTrener <= 0 || idClan <= 0)
                return false;

            return _trenerClanRepository.Exists(idTrener, idClan);
        }
    }
}