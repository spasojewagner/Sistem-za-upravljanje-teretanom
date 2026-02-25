using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class DolazakBusinessTests
    {
        private readonly Mock<IDolazakRepository> _dolazakRepositoryMock;
        private readonly Mock<IClanRepository> _clanRepositoryMock;
        private readonly Mock<IClanarinaRepository> _clanarinaRepositoryMock;
        private readonly DolazakBusiness _dolazakBusiness;

        public DolazakBusinessTests()
        {
            _dolazakRepositoryMock = new Mock<IDolazakRepository>();
            _clanRepositoryMock = new Mock<IClanRepository>();
            _clanarinaRepositoryMock = new Mock<IClanarinaRepository>();

            _dolazakBusiness = new DolazakBusiness(
                _dolazakRepositoryMock.Object,
                _clanRepositoryMock.Object,
                _clanarinaRepositoryMock.Object
            );
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            var datum = DateTime.Now;
            var dolazak = new Dolazak
            {
                ID_Dolaska = 1,
                ID_Clana = 1,
                ID_Clanarine = 1,
                Datum = datum,
                Vreme = datum.TimeOfDay,
                QR_kod = "QR_TEST_001"
            };

            var clan = new Clan { ID_Clana = 1, Ime = "Test" };
            var clanarina = new Clanarina
            {
                ID_Clanarine = 1,
                Datum_Pocetka = datum.AddDays(-5),
                Datum_Isteka = datum.AddDays(25)
            };

            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(clanarina);
            _dolazakRepositoryMock.Setup(x => x.Add(dolazak)).Returns(true);

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Dolazak je uspešno evidentiran", result.Message);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            var datum = DateTime.Now;
            var dolazak = new Dolazak
            {
                ID_Clana = 1,
                ID_Clanarine = 1,
                Datum = datum
            };

            var clan = new Clan { ID_Clana = 1 };
            var clanarina = new Clanarina
            {
                ID_Clanarine = 1,
                Datum_Pocetka = datum.AddDays(-5),
                Datum_Isteka = datum.AddDays(25)
            };

            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(clanarina);
            _dolazakRepositoryMock.Setup(x => x.Add(dolazak)).Returns(false);

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Greška pri evidenciji dolaska", result.Message);
        }

        [Fact]
        public void Add_NevalidanIDClana_VracaGresku()
        {
            // Arrange
            var dolazak = new Dolazak { ID_Clana = 0, ID_Clanarine = 1 };

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID člana", result.Message);
        }

        [Fact]
        public void Add_ClanNePostoji_VracaGresku()
        {
            // Arrange
            var dolazak = new Dolazak { ID_Clana = 999, ID_Clanarine = 1 };
            _clanRepositoryMock.Setup(x => x.Get(999)).Returns(new Clan());

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Član ne postoji", result.Message);
        }

        [Fact]
        public void Add_NevalidanIDClanarine_VracaGresku()
        {
            // Arrange
            var dolazak = new Dolazak { ID_Clana = 1, ID_Clanarine = 0 };
            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID članarine", result.Message);
        }

        [Fact]
        public void Add_ClanarinaNePostoji_VracaGresku()
        {
            // Arrange
            var dolazak = new Dolazak { ID_Clana = 1, ID_Clanarine = 999 };
            var clan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Get(999)).Returns(new Clanarina());

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Članarina ne postoji", result.Message);
        }

        [Fact]
        public void Add_ClanarinaIstekla_VracaGresku()
        {
            // Arrange
            var datum = DateTime.Now;
            var dolazak = new Dolazak
            {
                ID_Clana = 1,
                ID_Clanarine = 1,
                Datum = datum
            };

            var clan = new Clan { ID_Clana = 1 };
            var clanarina = new Clanarina
            {
                ID_Clanarine = 1,
                Datum_Pocetka = datum.AddDays(-30),
                Datum_Isteka = datum.AddDays(-5) // Istekla pre 5 dana
            };

            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(clanarina);

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Članarina nije aktivna za ovaj datum", result.Message);
        }

        [Fact]
        public void Add_DatumPrijePocetkaClanarine_VracaGresku()
        {
            // Arrange
            var datum = DateTime.Now;
            var dolazak = new Dolazak
            {
                ID_Clana = 1,
                ID_Clanarine = 1,
                Datum = datum
            };

            var clan = new Clan { ID_Clana = 1 };
            var clanarina = new Clanarina
            {
                ID_Clanarine = 1,
                Datum_Pocetka = datum.AddDays(5), // Počinje za 5 dana
                Datum_Isteka = datum.AddDays(35)
            };

            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _clanarinaRepositoryMock.Setup(x => x.Get(1)).Returns(clanarina);

            // Act
            var result = _dolazakBusiness.Add(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Članarina nije aktivna za ovaj datum", result.Message);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            var existingDolazak = new Dolazak { ID_Dolaska = 1 };
            _dolazakRepositoryMock.Setup(x => x.Get(1)).Returns(existingDolazak);
            _dolazakRepositoryMock.Setup(x => x.Delete(1)).Returns(true);

            // Act
            var result = _dolazakBusiness.Delete(1);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Dolazak je uspešno obrisan", result.Message);
        }

        [Fact]
        public void Delete_NepostojeciDolazak_VracaGresku()
        {
            // Arrange
            _dolazakRepositoryMock.Setup(x => x.Get(999)).Returns(new Dolazak());

            // Act
            var result = _dolazakBusiness.Delete(999);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Dolazak ne postoji", result.Message);
        }

        [Fact]
        public void Delete_NevalidanID_VracaGresku()
        {
            // Act
            var result = _dolazakBusiness.Delete(0);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID dolaska", result.Message);
        }

        #endregion

        #region Get Method Tests

        [Fact]
        public void Get_PostojeciDolazak_VracaDolazak()
        {
            // Arrange
            var expectedDolazak = new Dolazak
            {
                ID_Dolaska = 1,
                ID_Clana = 1,
                QR_kod = "QR_001"
            };

            _dolazakRepositoryMock.Setup(x => x.Get(1)).Returns(expectedDolazak);

            // Act
            var result = _dolazakBusiness.Get(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedDolazak.ID_Dolaska, result.ID_Dolaska);
        }

        [Fact]
        public void Get_NepostojeciDolazak_VracaNull()
        {
            // Arrange
            _dolazakRepositoryMock.Setup(x => x.Get(999)).Returns(new Dolazak());

            // Act
            var result = _dolazakBusiness.Get(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAll Method Tests

        [Fact]
        public void GetAll_PostojeDolasci_VracaListuDolazaka()
        {
            // Arrange
            var dolasci = new List<Dolazak>
            {
                new Dolazak { ID_Dolaska = 1, ID_Clana = 1 },
                new Dolazak { ID_Dolaska = 2, ID_Clana = 2 }
            };

            _dolazakRepositoryMock.Setup(x => x.GetAll()).Returns(dolasci);

            // Act
            var result = _dolazakBusiness.GetAll();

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
            var dolazak = new Dolazak
            {
                ID_Dolaska = 1,
                ID_Clana = 1,
                ID_Clanarine = 1
            };

            var existingDolazak = new Dolazak { ID_Dolaska = 1 };
            _dolazakRepositoryMock.Setup(x => x.Get(1)).Returns(existingDolazak);
            _dolazakRepositoryMock.Setup(x => x.Update(dolazak)).Returns(true);

            // Act
            var result = _dolazakBusiness.Update(dolazak);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Dolazak je uspešno ažuriran", result.Message);
        }

        [Fact]
        public void Update_NepostojeciDolazak_VracaGresku()
        {
            // Arrange
            var dolazak = new Dolazak { ID_Dolaska = 999 };
            _dolazakRepositoryMock.Setup(x => x.Get(999)).Returns(new Dolazak());

            // Act
            var result = _dolazakBusiness.Update(dolazak);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Dolazak ne postoji", result.Message);
        }

        #endregion

        #region GetByIdClana Method Tests

        [Fact]
        public void GetByIdClana_PostojeDolasciZaClana_VracaListu()
        {
            // Arrange
            var dolasci = new List<Dolazak>
            {
                new Dolazak { ID_Dolaska = 1, ID_Clana = 1 },
                new Dolazak { ID_Dolaska = 2, ID_Clana = 1 }
            };

            _dolazakRepositoryMock.Setup(x => x.GetByIdClana(1)).Returns(dolasci);

            // Act
            var result = _dolazakBusiness.GetByIdClana(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        #endregion

        #region GetByQRKod Method Tests

        [Fact]
        public void GetByQRKod_PostojeciQRKod_VracaDolazak()
        {
            // Arrange
            var expectedDolazak = new Dolazak
            {
                ID_Dolaska = 1,
                QR_kod = "QR_TEST_123"
            };

            _dolazakRepositoryMock.Setup(x => x.GetByQRKod("QR_TEST_123")).Returns(expectedDolazak);

            // Act
            var result = _dolazakBusiness.GetByQRKod("QR_TEST_123");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("QR_TEST_123", result.QR_kod);
        }

        [Fact]
        public void GetByQRKod_NepostojeciQRKod_VracaNull()
        {
            // Arrange
            _dolazakRepositoryMock.Setup(x => x.GetByQRKod("NEPOSTOJI")).Returns(new Dolazak());

            // Act
            var result = _dolazakBusiness.GetByQRKod("NEPOSTOJI");

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetBrojDolazakaZaDanas Method Tests

        [Fact]
        public void GetBrojDolazakaZaDanas_ImaDanasnjihDolazaka_VracaBroj()
        {
            // Arrange
            _dolazakRepositoryMock.Setup(x => x.GetBrojDolazakaZaDanas()).Returns(15);

            // Act
            var result = _dolazakBusiness.GetBrojDolazakaZaDanas();

            // Assert
            Assert.Equal(15, result);
        }

        #endregion
    }
}