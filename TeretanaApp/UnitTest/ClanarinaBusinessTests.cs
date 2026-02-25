using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class ClanarinaBusinessTests
    {
        private readonly Mock<IClanarinaRepository> _clanarinaRepositoryMock;
        private readonly Mock<IClanRepository> _clanRepositoryMock;
        private readonly ClanarinarBusiness _clanarinarBusiness;

        public ClanarinaBusinessTests()
        {
            _clanarinaRepositoryMock = new Mock<IClanarinaRepository>();
            _clanRepositoryMock = new Mock<IClanRepository>();

            _clanarinarBusiness = new ClanarinarBusiness(
                _clanarinaRepositoryMock.Object,
                _clanRepositoryMock.Object
            );
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            var clanarina = new Clanarina
            {
                ID_Clanarine = 1,
                ID_Clana = 1,
                Tip = "Mesečna",
                Duzina = 30,
                Datum_Pocetka = DateTime.Now,
                Datum_Isteka = DateTime.Now.AddDays(30)
            };

            var clan = new Clan { ID_Clana = 1, Ime = "Test" };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Add(clanarina)).Returns(true);

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Članarina je uspešno dodata", result.Message);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            var clanarina = new Clanarina
            {
                ID_Clana = 1,
                Tip = "Mesečna",
                Duzina = 30,
                Datum_Pocetka = DateTime.Now,
                Datum_Isteka = DateTime.Now.AddDays(30)
            };

            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Add(clanarina)).Returns(false);

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Greška pri dodavanju članarine", result.Message);
        }

        [Fact]
        public void Add_NevalidanIDClana_VracaGresku()
        {
            // Arrange
            var clanarina = new Clanarina { ID_Clana = 0 };

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID člana", result.Message);
        }

        [Fact]
        public void Add_ClanNePostoji_VracaGresku()
        {
            // Arrange
            var clanarina = new Clanarina { ID_Clana = 999 };
            _clanRepositoryMock.Setup(x => x.Get(999)).Returns(new Clan());

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Član ne postoji", result.Message);
        }

        [Fact]
        public void Add_PrazanTip_VracaGresku()
        {
            // Arrange
            var clanarina = new Clanarina { ID_Clana = 1, Tip = "" };
            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Tip članarine je obavezan", result.Message);
        }

        [Fact]
        public void Add_NevalidnaDuzina_VracaGresku()
        {
            // Arrange
            var clanarina = new Clanarina { ID_Clana = 1, Tip = "Test", Duzina = 0 };
            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Dužina članarine mora biti između 1 i 365 dana", result.Message);
        }

        [Fact]
        public void Add_DuzinaPreko365_VracaGresku()
        {
            // Arrange
            var clanarina = new Clanarina { ID_Clana = 1, Tip = "Test", Duzina = 400 };
            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Dužina članarine mora biti između 1 i 365 dana", result.Message);
        }

        [Fact]
        public void Add_DatumIstekaPrijePocetak_VracaGresku()
        {
            // Arrange
            var datum = DateTime.Now;
            var clanarina = new Clanarina
            {
                ID_Clana = 1,
                Tip = "Test",
                Duzina = 30,
                Datum_Pocetka = datum,
                Datum_Isteka = datum.AddDays(-5) // Isteka pre nego što počne
            };
            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);

            // Act
            var result = _clanarinarBusiness.Add(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Datum isteka mora biti posle datuma početka", result.Message);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            var existingClanarina = new Clanarina { ID_Clanarine = 1 };
            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(existingClanarina);
            _clanarinaRepositoryMock.Setup(x => x.Delete(1)).Returns(true);

            // Act
            var result = _clanarinarBusiness.Delete(1);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Članarina je uspešno obrisana", result.Message);
        }

        [Fact]
        public void Delete_NepostojecaClanarina_VracaGresku()
        {
            // Arrange
            _clanarinaRepositoryMock.Setup(x => x.Get(999)).Returns(new Clanarina());

            // Act
            var result = _clanarinarBusiness.Delete(999);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Članarina ne postoji", result.Message);
        }

        [Fact]
        public void Delete_NevalidanID_VracaGresku()
        {
            // Act
            var result = _clanarinarBusiness.Delete(0);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID članarine", result.Message);
        }

        #endregion

        #region Get Method Tests

        [Fact]
        public void Get_PostojecaClanarina_VracaClanarinu()
        {
            // Arrange
            var expectedClanarina = new Clanarina
            {
                ID_Clanarine = 1,
                ID_Clana = 1,
                Tip = "Mesečna"
            };

            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(expectedClanarina);

            // Act
            var result = _clanarinarBusiness.Get(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedClanarina.ID_Clanarine, result.ID_Clanarine);
        }

        [Fact]
        public void Get_NepostojecaClanarina_VracaNull()
        {
            // Arrange
            _clanarinaRepositoryMock.Setup(x => x.Get(999)).Returns(new Clanarina());

            // Act
            var result = _clanarinarBusiness.Get(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAll Method Tests

        [Fact]
        public void GetAll_PostojeClanarine_VracaListuClanarina()
        {
            // Arrange
            var clanarine = new List<Clanarina>
            {
                new Clanarina { ID_Clanarine = 1, ID_Clana = 1 },
                new Clanarina { ID_Clanarine = 2, ID_Clana = 2 }
            };

            _clanarinaRepositoryMock.Setup(x => x.GetAll()).Returns(clanarine);

            // Act
            var result = _clanarinarBusiness.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        #endregion

        #region Update Method Tests

        [Fact]
        public void Update_UspesnaIzmena_VracaStatusTrue()
        {
            // Arrange
            var clanarina = new Clanarina
            {
                ID_Clanarine = 1,
                ID_Clana = 1,
                Tip = "Godišnja",
                Duzina = 365
            };

            var existingClanarina = new Clanarina { ID_Clanarine = 1 };
            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(existingClanarina);
            _clanarinaRepositoryMock.Setup(x => x.Update(clanarina)).Returns(true);

            // Act
            var result = _clanarinarBusiness.Update(clanarina);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Članarina je uspešno ažurirana", result.Message);
        }

        [Fact]
        public void Update_NepostojecaClanarina_VracaGresku()
        {
            // Arrange
            var clanarina = new Clanarina { ID_Clanarine = 999 };
            _clanarinaRepositoryMock.Setup(x => x.Get(999)).Returns(new Clanarina());

            // Act
            var result = _clanarinarBusiness.Update(clanarina);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Članarina ne postoji", result.Message);
        }

        #endregion

        #region GetAktivnaClanarina Tests

        [Fact]
        public void GetAktivnaClanarina_PostojiAktivna_VracaClanarinu()
        {
            // Arrange
            var aktivnaClanarina = new Clanarina
            {
                ID_Clanarine = 1,
                ID_Clana = 1
            };

            _clanarinaRepositoryMock.Setup(x => x.GetAktivnaClanarina(1)).Returns(aktivnaClanarina);

            // Act
            var result = _clanarinarBusiness.GetAktivnaClanarina(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.ID_Clanarine);
        }

        [Fact]
        public void GetAktivnaClanarina_NemaAktivne_VracaNull()
        {
            // Arrange
            _clanarinaRepositoryMock.Setup(x => x.GetAktivnaClanarina(999)).Returns(new Clanarina());

            // Act
            var result = _clanarinarBusiness.GetAktivnaClanarina(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetIstekleClanarine Tests

        [Fact]
        public void GetIstekleClanarine_PostojeIstekle_VracaListu()
        {
            // Arrange
            var istekleClanarine = new List<Clanarina>
            {
                new Clanarina { ID_Clanarine = 1 },
                new Clanarina { ID_Clanarine = 2 }
            };

            _clanarinaRepositoryMock.Setup(x => x.GetIstekleClanarine()).Returns(istekleClanarine);

            // Act
            var result = _clanarinarBusiness.GetIstekleClanarine();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        #endregion

        #region GetByIdClana Tests

        [Fact]
        public void GetByIdClana_PostojeClanarine_VracaListu()
        {
            // Arrange
            var clanarine = new List<Clanarina>
            {
                new Clanarina { ID_Clanarine = 1, ID_Clana = 1 },
                new Clanarina { ID_Clanarine = 2, ID_Clana = 1 }
            };

            _clanarinaRepositoryMock.Setup(x => x.GetByIdClana(1)).Returns(clanarine);

            // Act
            var result = _clanarinarBusiness.GetByIdClana(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        #endregion
    }
}