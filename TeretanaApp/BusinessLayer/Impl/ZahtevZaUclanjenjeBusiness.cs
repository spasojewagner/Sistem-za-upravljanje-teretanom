using BusinessLayer.Abstract;
using Core.Result;
using DAL.Abstract;
using Entities;

namespace BusinessLayer.Impl
{
    public class ZahtevZaUclanjenjeBusiness : IZahtevZaUclanjenjeBusiness
    {
        private readonly IZahtevZaUclanjenjeRepository _zahtevRepository;
        private readonly IRadnikRepository _radnikRepository;

        public ZahtevZaUclanjenjeBusiness(
            IZahtevZaUclanjenjeRepository zahtevRepository,
            IRadnikRepository radnikRepository)
        {
            _zahtevRepository = zahtevRepository;
            _radnikRepository = radnikRepository;
        }

        public ResultWrapper Add(ZahtevZaUclanjenje zahtev)
        {
            // Ako je ID_Radnika popunjeno — proveri da li radnik postoji
            // Ako je null ili 0 — korisnik sam podnosi zahtev, preskačemo proveru
            if (zahtev.ID_Radnika.HasValue && zahtev.ID_Radnika.Value > 0)
            {
                var radnik = _radnikRepository.Get(zahtev.ID_Radnika.Value);
                if (radnik == null || radnik.ID_Radnika == 0)
                    return new ResultWrapper { Status = false, Message = "Radnik ne postoji" };
            }
            else
            {
                // Normalizuj — postavi na null umesto 0
                zahtev.ID_Radnika = null;
            }

            if (string.IsNullOrWhiteSpace(zahtev.Ime))
                return new ResultWrapper { Status = false, Message = "Ime je obavezno" };

            if (string.IsNullOrWhiteSpace(zahtev.Prezime))
                return new ResultWrapper { Status = false, Message = "Prezime je obavezno" };

            zahtev.Datum_Upisa = DateTime.Now;

            try
            {
                bool result = _zahtevRepository.Add(zahtev);
                return result
                    ? new ResultWrapper { Status = true, Message = "Zahtev za učlanjenje je uspešno kreiran" }
                    : new ResultWrapper { Status = false, Message = "Greška pri kreiranju zahteva" };
            }
            catch (Exception ex)
            {
                return new ResultWrapper { Status = false, Message = $"Greška: {ex.Message}" };
            }
        }

        public ResultWrapper Update(ZahtevZaUclanjenje zahtev)
        {
            if (zahtev.ID_Zahteva <= 0)
                return new ResultWrapper { Status = false, Message = "Nevažeći ID zahteva" };

            var existing = _zahtevRepository.Get(zahtev.ID_Zahteva);
            if (existing == null || existing.ID_Zahteva == 0)
                return new ResultWrapper { Status = false, Message = "Zahtev ne postoji" };

            if (string.IsNullOrWhiteSpace(zahtev.Ime))
                return new ResultWrapper { Status = false, Message = "Ime je obavezno" };

            if (string.IsNullOrWhiteSpace(zahtev.Prezime))
                return new ResultWrapper { Status = false, Message = "Prezime je obavezno" };

            try
            {
                bool result = _zahtevRepository.Update(zahtev);
                return result
                    ? new ResultWrapper { Status = true, Message = "Zahtev je uspešno ažuriran" }
                    : new ResultWrapper { Status = false, Message = "Greška pri ažuriranju zahteva" };
            }
            catch (Exception ex)
            {
                return new ResultWrapper { Status = false, Message = $"Greška: {ex.Message}" };
            }
        }

        public ResultWrapper Delete(int id)
        {
            if (id <= 0)
                return new ResultWrapper { Status = false, Message = "Nevažeći ID zahteva" };

            var existing = _zahtevRepository.Get(id);
            if (existing == null || existing.ID_Zahteva == 0)
                return new ResultWrapper { Status = false, Message = "Zahtev ne postoji" };

            try
            {
                bool result = _zahtevRepository.Delete(id);
                return result
                    ? new ResultWrapper { Status = true, Message = "Zahtev je uspešno obrisan" }
                    : new ResultWrapper { Status = false, Message = "Greška pri brisanju zahteva" };
            }
            catch (Exception ex)
            {
                return new ResultWrapper { Status = false, Message = $"Greška: {ex.Message}" };
            }
        }

        public ZahtevZaUclanjenje? Get(int id)
        {
            if (id <= 0) return null;
            var zahtev = _zahtevRepository.Get(id);
            return zahtev.ID_Zahteva > 0 ? zahtev : null;
        }

        public List<ZahtevZaUclanjenje> GetAll()
            => _zahtevRepository.GetAll();

        public List<ZahtevZaUclanjenje> GetByIdRadnika(int idRadnika)
        {
            if (idRadnika <= 0) return new List<ZahtevZaUclanjenje>();
            return _zahtevRepository.GetByIdRadnika(idRadnika);
        }

        public List<ZahtevZaUclanjenje> GetByDatumUpisa(DateTime datum)
            => _zahtevRepository.GetByDatumUpisa(datum);
    }
}