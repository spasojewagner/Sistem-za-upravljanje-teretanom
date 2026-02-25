using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class TrenerBusinessTests
    {
        private readonly Mock<ITrenerRepository> _trenerRepositoryMock;
        private readonly TrenerBusiness _trenerBusiness;

        public TrenerBusinessTests()
        {
            _trenerRepositoryMock = new Mock<ITrenerRepository>();
            _trenerBusiness = new TrenerBusiness(_trenerRepositoryMock.Object);
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            var trener = new Trener
            {
                ID_Trainer = 1,
                Ime_Prezime = "Marko Markovic",
                Specijalizacija = "Fitnes",
                Email = "marko@gym.com"
            };

            _trenerRepositoryMock.Setup(x => x.GetByEmail(trener.Email)).Returns(new Trener());
            _trenerRepositoryMock.Setup(x => x.Add(trener)).Returns(true);

            // Act
            var result = _trenerBusiness.Add(trener);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Trener je uspešno dodat", result.Message);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            var trener = new Trener
            {
                Ime_Prezime = "Marko Markovic",
                Email = "marko@gym.com"
            };

            _trenerRepositoryMock.Setup(x => x.GetByEmail(trener.Email)).Returns(new Trener());
            _trenerRepositoryMock.Setup(x => x.Add(trener)).Returns(false);

            // Act
            var result = _trenerBusiness.Add(trener);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Greška pri dodavanju trenera", result.Message);
        }

        [Fact]
        public void Add_PraznoImePrezime_VracaGresku()
        {
            // Arrange
            var trener = new Trener { Ime_Prezime = "" };

            // Act
            var result = _trenerBusiness.Add(trener);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Ime i prezime su obavezni", result.Message);
        }

        [Fact]
        public void Add_EmailVecPostoji_VracaGresku()
        {
            // Arrange
            var trener = new Trener
            {
                Ime_Prezime = "Marko Markovic",
                Email = "existing@email.com"
            };

            var existingTrener = new Trener { ID_Trainer = 1, Email = "existing@email.com" };
            _trenerRepositoryMock.Setup(x => x.GetByEmail(trener.Email)).Returns(existingTrener);

            // Act
            var result = _trenerBusiness.Add(trener);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Trener sa ovim email-om već postoji", result.Message);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            var existingTrener = new Trener { ID_Trainer = 1, Ime_Prezime = "Test" };
            _trenerRepositoryMock.Setup(x => x.Get(1)).Returns(existingTrener);
            _trenerRepositoryMock.Setup(x => x.Delete(1)).Returns(true);

            // Act
            var result = _trenerBusiness.Delete(1);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Trener je uspešno obrisan", result.Message);
        }

        [Fact]
        public void Delete_NepostojeciTrener_VracaGresku()
        {
            // Arrange
            _trenerRepositoryMock.Setup(x => x.Get(999)).Returns(new Trener());

            // Act
            var result = _trenerBusiness.Delete(999);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Trener ne postoji", result.Message);
        }

        #endregion

        #region Get Method Tests

        [Fact]
        public void Get_PostojeciTrener_VracaTrenera()
        {
            // Arrange
            var expectedTrener = new Trener
            {
                ID_Trainer = 1,
                Ime_Prezime = "Marko Markovic"
            };

            _trenerRepositoryMock.Setup(x => x.Get(1)).Returns(expectedTrener);

            // Act
            var result = _trenerBusiness.Get(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedTrener.ID_Trainer, result.ID_Trainer);
        }

        [Fact]
        public void Get_NepostojeciTrener_VracaNull()
        {
            // Arrange
            _trenerRepositoryMock.Setup(x => x.Get(999)).Returns(new Trener());

            // Act
            var result = _trenerBusiness.Get(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAll Method Tests

        [Fact]
        public void GetAll_PostojeTreneri_VracaListuTrenera()
        {
            // Arrange
            var treneri = new List<Trener>
            {
                new Trener { ID_Trainer = 1, Ime_Prezime = "Marko Markovic" },
                new Trener { ID_Trainer = 2, Ime_Prezime = "Ana Anic" }
            };

            _trenerRepositoryMock.Setup(x => x.GetAll()).Returns(treneri);

            // Act
            var result = _trenerBusiness.GetAll();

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
            var trener = new Trener
            {
                ID_Trainer = 1,
                Ime_Prezime = "Marko Markovic Izmenjen"
            };

            var existingTrener = new Trener { ID_Trainer = 1 };
            _trenerRepositoryMock.Setup(x => x.Get(1)).Returns(existingTrener);
            _trenerRepositoryMock.Setup(x => x.Update(trener)).Returns(true);

            // Act
            var result = _trenerBusiness.Update(trener);

            // Assert
            Assert.True(result.Status);
            Assert.Equal("Trener je uspešno ažuriran", result.Message);
        }

        [Fact]
        public void Update_NepostojeciTrener_VracaGresku()
        {
            // Arrange
            var trener = new Trener { ID_Trainer = 999, Ime_Prezime = "Test" };
            _trenerRepositoryMock.Setup(x => x.Get(999)).Returns(new Trener());

            // Act
            var result = _trenerBusiness.Update(trener);

            // Assert
            Assert.False(result.Status);
            Assert.Equal("Trener ne postoji", result.Message);
        }

        #endregion
    }
}