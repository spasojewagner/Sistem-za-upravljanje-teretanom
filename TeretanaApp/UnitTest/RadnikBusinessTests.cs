using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class RadnikBusinessTests
    {
        private readonly Mock<IRadnikRepository> _radnikRepositoryMock;
        private readonly RadnikBusiness _radnikBusiness;

        public RadnikBusinessTests()
        {
            _radnikRepositoryMock = new Mock<IRadnikRepository>();
            _radnikBusiness = new RadnikBusiness(_radnikRepositoryMock.Object);
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            var radnik = new Radnik
            {
                ID_Radnika = 1,
                Ime = "Jovana",
                Prezime = "Jović",
                Email = "jovana@gym.com"
            };

            _radnikRepositoryMock.Setup(x => x.GetByEmail(radnik.Email)).Returns(new Radnik());
            _radnikRepositoryMock.Setup(x => x.Add(radnik)).Returns(true);

            // Act
            var result = _radnikBusiness.Add(radnik);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Radnik je uspešno dodat", result.Message);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            var radnik = new Radnik
            {
                Ime = "Jovana",
                Prezime = "Jović",
                Email = "jovana@gym.com"
            };

            _radnikRepositoryMock.Setup(x => x.GetByEmail(radnik.Email)).Returns(new Radnik());
            _radnikRepositoryMock.Setup(x => x.Add(radnik)).Returns(false);

            // Act
            var result = _radnikBusiness.Add(radnik);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Greška pri dodavanju radnika", result.Message);
        }

        [Fact]
        public void Add_PraznoIme_VracaGresku()
        {
            // Arrange
            var radnik = new Radnik { Ime = "", Prezime = "Jović" };

            // Act
            var result = _radnikBusiness.Add(radnik);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Ime je obavezno", result.Message);
        }

        [Fact]
        public void Add_PraznoPrezime_VracaGresku()
        {
            // Arrange
            var radnik = new Radnik { Ime = "Jovana", Prezime = "" };

            // Act
            var result = _radnikBusiness.Add(radnik);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Prezime je obavezno", result.Message);
        }

        [Fact]
        public void Add_EmailVecPostoji_VracaGresku()
        {
            // Arrange
            var radnik = new Radnik
            {
                Ime = "Jovana",
                Prezime = "Jović",
                Email = "existing@email.com"
            };

            var existingRadnik = new Radnik { ID_Radnika = 1, Email = "existing@email.com" };
            _radnikRepositoryMock.Setup(x => x.GetByEmail(radnik.Email)).Returns(existingRadnik);

            // Act
            var result = _radnikBusiness.Add(radnik);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Radnik sa ovim email-om već postoji", result.Message);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            var existingRadnik = new Radnik { ID_Radnika = 1, Ime = "Test" };
            _radnikRepositoryMock.Setup(x => x.Get(1)).Returns(existingRadnik);
            _radnikRepositoryMock.Setup(x => x.Delete(1)).Returns(true);

            // Act
            var result = _radnikBusiness.Delete(1);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Radnik je uspešno obrisan", result.Message);
        }

        [Fact]
        public void Delete_NepostojeciRadnik_VracaGresku()
        {
            // Arrange
            _radnikRepositoryMock.Setup(x => x.Get(999)).Returns(new Radnik());

            // Act
            var result = _radnikBusiness.Delete(999);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Radnik ne postoji", result.Message);
        }

        [Fact]
        public void Delete_NevalidanID_VracaGresku()
        {
            // Act
            var result = _radnikBusiness.Delete(0);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Nevažeći ID radnika", result.Message);
        }

        #endregion

        #region Get Method Tests

        [Fact]
        public void Get_PostojeciRadnik_VracaRadnika()
        {
            // Arrange
            var expectedRadnik = new Radnik
            {
                ID_Radnika = 1,
                Ime = "Jovana",
                Prezime = "Jović"
            };

            _radnikRepositoryMock.Setup(x => x.Get(1)).Returns(expectedRadnik);

            // Act
            var result = _radnikBusiness.Get(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedRadnik.ID_Radnika, result.ID_Radnika);
        }

        [Fact]
        public void Get_NepostojeciRadnik_VracaNull()
        {
            // Arrange
            _radnikRepositoryMock.Setup(x => x.Get(999)).Returns(new Radnik());

            // Act
            var result = _radnikBusiness.Get(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAll Method Tests

        [Fact]
        public void GetAll_PostojeRadnici_VracaListuRadnika()
        {
            // Arrange
            var radnici = new List<Radnik>
            {
                new Radnik { ID_Radnika = 1, Ime = "Jovana", Prezime = "Jović" },
                new Radnik { ID_Radnika = 2, Ime = "Milan", Prezime = "Milić" }
            };

            _radnikRepositoryMock.Setup(x => x.GetAll()).Returns(radnici);

            // Act
            var result = _radnikBusiness.GetAll();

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
            var radnik = new Radnik
            {
                ID_Radnika = 1,
                Ime = "Jovana",
                Prezime = "Jović Izmenjena"
            };

            var existingRadnik = new Radnik { ID_Radnika = 1 };
            _radnikRepositoryMock.Setup(x => x.Get(1)).Returns(existingRadnik);
            _radnikRepositoryMock.Setup(x => x.Update(radnik)).Returns(true);

            // Act
            var result = _radnikBusiness.Update(radnik);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Radnik je uspešno ažuriran", result.Message);
        }

        [Fact]
        public void Update_NepostojeciRadnik_VracaGresku()
        {
            // Arrange
            var radnik = new Radnik { ID_Radnika = 999, Ime = "Test", Prezime = "Test" };
            _radnikRepositoryMock.Setup(x => x.Get(999)).Returns(new Radnik());

            // Act
            var result = _radnikBusiness.Update(radnik);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Radnik ne postoji", result.Message);
        }

        #endregion

        #region GetByEmail Method Tests

        [Fact]
        public void GetByEmail_PostojeciEmail_VracaRadnika()
        {
            // Arrange
            var expectedRadnik = new Radnik
            {
                ID_Radnika = 1,
                Email = "jovana@gym.com"
            };

            _radnikRepositoryMock.Setup(x => x.GetByEmail("jovana@gym.com")).Returns(expectedRadnik);

            // Act
            var result = _radnikBusiness.GetByEmail("jovana@gym.com");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("jovana@gym.com", result.Email);
        }

        [Fact]
        public void GetByEmail_NepostojeciEmail_VracaNull()
        {
            // Arrange
            _radnikRepositoryMock.Setup(x => x.GetByEmail("nepostoji@email.com")).Returns(new Radnik());

            // Act
            var result = _radnikBusiness.GetByEmail("nepostoji@email.com");

            // Assert
            Assert.Null(result);
        }

        #endregion
    }
}