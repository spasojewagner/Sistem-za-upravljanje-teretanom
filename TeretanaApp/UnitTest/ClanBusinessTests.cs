using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class ClanBusinessTests
    {
        private readonly Mock<IClanRepository> _clanRepositoryMock;
        private readonly ClanBusiness _clanBusiness;

        public ClanBusinessTests()
        {
            _clanRepositoryMock = new Mock<IClanRepository>();
            _clanBusiness = new ClanBusiness(_clanRepositoryMock.Object);
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            var clan = new Clan
            {
                ID_Clana = 1,
                Ime = "Marko",
                Prezime = "Markovic",
                Email = "marko@email.com",
                Telefon = "0601234567"
            };

            _clanRepositoryMock.Setup(x => x.GetByEmail(clan.Email)).Returns(new Clan());
            _clanRepositoryMock.Setup(x => x.Add(clan)).Returns(true);

            // Act
            var result = _clanBusiness.Add(clan);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Član je uspešno dodat", result.Message);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            var clan = new Clan
            {
                ID_Clana = 1,
                Ime = "Marko",
                Prezime = "Markovic",
                Email = "marko@email.com"
            };

            _clanRepositoryMock.Setup(x => x.GetByEmail(clan.Email)).Returns(new Clan());
            _clanRepositoryMock.Setup(x => x.Add(clan)).Returns(false);

            // Act
            var result = _clanBusiness.Add(clan);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Greška pri dodavanju člana", result.Message);
        }

        [Fact]
        public void Add_PraznoIme_VracaGresku()
        {
            // Arrange
            var clan = new Clan
            {
                Ime = "",
                Prezime = "Markovic"
            };

            // Act
            var result = _clanBusiness.Add(clan);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Ime je obavezno", result.Message);
        }

        [Fact]
        public void Add_PraznoPrezime_VracaGresku()
        {
            // Arrange
            var clan = new Clan
            {
                Ime = "Marko",
                Prezime = ""
            };

            // Act
            var result = _clanBusiness.Add(clan);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Prezime je obavezno", result.Message);
        }

        [Fact]
        public void Add_EmailVecPostoji_VracaGresku()
        {
            // Arrange
            var clan = new Clan
            {
                Ime = "Marko",
                Prezime = "Markovic",
                Email = "existing@email.com"
            };

            var existingClan = new Clan { ID_Clana = 1, Email = "existing@email.com" };
            _clanRepositoryMock.Setup(x => x.GetByEmail(clan.Email)).Returns(existingClan);

            // Act
            var result = _clanBusiness.Add(clan);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Član sa ovim email-om već postoji", result.Message);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            var existingClan = new Clan { ID_Clana = 1, Ime = "Test" };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(existingClan);
            _clanRepositoryMock.Setup(x => x.Delete(1)).Returns(true);

            // Act
            var result = _clanBusiness.Delete(1);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Član je uspešno obrisan", result.Message);
        }

        [Fact]
        public void Delete_NepostojeciClan_VracaGresku()
        {
            // Arrange
            _clanRepositoryMock.Setup(x => x.Get(999)).Returns(new Clan());

            // Act
            var result = _clanBusiness.Delete(999);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Član ne postoji", result.Message);
        }

        [Fact]
        public void Delete_NevalidanID_VracaGresku()
        {
            // Act
            var result = _clanBusiness.Delete(0);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID člana", result.Message);
        }

        #endregion

        #region Get Method Tests

        [Fact]
        public void Get_PostojeciClan_VracaClana()
        {
            // Arrange
            var expectedClan = new Clan
            {
                ID_Clana = 1,
                Ime = "Marko",
                Prezime = "Markovic",
                Email = "marko@email.com"
            };

            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(expectedClan);

            // Act
            var result = _clanBusiness.Get(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedClan.ID_Clana, result.ID_Clana);
            Assert.Equal(expectedClan.Ime, result.Ime);
        }

        [Fact]
        public void Get_NepostojeciClan_VracaNull()
        {
            // Arrange
            _clanRepositoryMock.Setup(x => x.Get(999)).Returns(new Clan());

            // Act
            var result = _clanBusiness.Get(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void Get_NevalidanID_VracaNull()
        {
            // Act
            var result = _clanBusiness.Get(0);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAll Method Tests

        [Fact]
        public void GetAll_PostojeClanovi_VracaListuClanova()
        {
            // Arrange
            var clanovi = new List<Clan>
            {
                new Clan { ID_Clana = 1, Ime = "Marko", Prezime = "Markovic" },
                new Clan { ID_Clana = 2, Ime = "Ana", Prezime = "Anic" }
            };

            _clanRepositoryMock.Setup(x => x.GetAll()).Returns(clanovi);

            // Act
            var result = _clanBusiness.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetAll_NemaClanova_VracaPraznuListu()
        {
            // Arrange
            _clanRepositoryMock.Setup(x => x.GetAll()).Returns(new List<Clan>());

            // Act
            var result = _clanBusiness.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region Update Method Tests

        [Fact]
        public void Update_UspesnaIzmena_VracaStatusTrue()
        {
            // Arrange
            var clan = new Clan
            {
                ID_Clana = 1,
                Ime = "Marko",
                Prezime = "Markovic Izmenjen",
                Email = "novi@email.com"
            };

            var existingClan = new Clan { ID_Clana = 1 };
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(existingClan);
            _clanRepositoryMock.Setup(x => x.Update(clan)).Returns(true);

            // Act
            var result = _clanBusiness.Update(clan);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Član je uspešno ažuriran", result.Message);
        }

        [Fact]
        public void Update_NepostojeciClan_VracaGresku()
        {
            // Arrange
            var clan = new Clan { ID_Clana = 999, Ime = "Test", Prezime = "Test" };
            _clanRepositoryMock.Setup(x => x.Get(999)).Returns(new Clan());

            // Act
            var result = _clanBusiness.Update(clan);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Član ne postoji", result.Message);
        }

        [Fact]
        public void Update_NevalidanID_VracaGresku()
        {
            // Arrange
            var clan = new Clan { ID_Clana = 0, Ime = "Test", Prezime = "Test" };

            // Act
            var result = _clanBusiness.Update(clan);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID člana", result.Message);
        }

        #endregion

        #region GetByEmail Method Tests

        [Fact]
        public void GetByEmail_PostojeciEmail_VracaClana()
        {
            // Arrange
            var expectedClan = new Clan
            {
                ID_Clana = 1,
                Ime = "Marko",
                Prezime = "Markovic",
                Email = "marko@email.com"
            };

            _clanRepositoryMock.Setup(x => x.GetByEmail("marko@email.com")).Returns(expectedClan);

            // Act
            var result = _clanBusiness.GetByEmail("marko@email.com");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("marko@email.com", result.Email);
        }

        [Fact]
        public void GetByEmail_NepostojeciEmail_VracaNull()
        {
            // Arrange
            _clanRepositoryMock.Setup(x => x.GetByEmail("nepostoji@email.com")).Returns(new Clan());

            // Act
            var result = _clanBusiness.GetByEmail("nepostoji@email.com");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetByEmail_PrazanEmail_VracaNull()
        {
            // Act
            var result = _clanBusiness.GetByEmail("");

            // Assert
            Assert.Null(result);
        }

        #endregion
    }
}