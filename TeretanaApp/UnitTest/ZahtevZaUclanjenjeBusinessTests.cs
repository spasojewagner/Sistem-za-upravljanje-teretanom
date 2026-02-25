using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class ZahtevZaUclanjenjeBusinessTests
    {
        private readonly Mock<IZahtevZaUclanjenjeRepository> _zahtevRepositoryMock;
        private readonly Mock<IRadnikRepository> _radnikRepositoryMock;
        private readonly ZahtevZaUclanjenjeBusiness _zahtevBusiness;

        public ZahtevZaUclanjenjeBusinessTests()
        {
            _zahtevRepositoryMock = new Mock<IZahtevZaUclanjenjeRepository>();
            _radnikRepositoryMock = new Mock<IRadnikRepository>();

            _zahtevBusiness = new ZahtevZaUclanjenjeBusiness(
                _zahtevRepositoryMock.Object,
                _radnikRepositoryMock.Object
            );
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            var zahtev = new ZahtevZaUclanjenje
            {
                ID_Zahteva = 1,
                ID_Radnika = 1,
                Ime = "Nikola",
                Prezime = "Nikolić",
                Email = "nikola@email.com",
                Telefon = "0603333333",
                Datum_Upisa = DateTime.Now
            };

            var radnik = new Radnik { ID_Radnika = 1 };
            _radnikRepositoryMock.Setup(x => x.Get(1)).Returns(radnik);
            _zahtevRepositoryMock.Setup(x => x.Add(zahtev)).Returns(true);

            // Act
            var result = _zahtevBusiness.Add(zahtev);

            // Assert
            Assert.True(result.Status);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            var zahtev = new ZahtevZaUclanjenje
            {
                ID_Radnika = 1,
                Ime = "Test",
                Prezime = "Test"
            };

            var radnik = new Radnik { ID_Radnika = 1 };
            _radnikRepositoryMock.Setup(x => x.Get(1)).Returns(radnik);
            _zahtevRepositoryMock.Setup(x => x.Add(zahtev)).Returns(false);

            // Act
            var result = _zahtevBusiness.Add(zahtev);

            // Assert
            Assert.False(result.Status);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            var existingZahtev = new ZahtevZaUclanjenje { ID_Zahteva = 1 };
            _zahtevRepositoryMock.Setup(x => x.Get(1)).Returns(existingZahtev);
            _zahtevRepositoryMock.Setup(x => x.Delete(1)).Returns(true);

            // Act
            var result = _zahtevBusiness.Delete(1);

            // Assert
            Assert.True(result.Status);
        }

        [Fact]
        public void Delete_NeuspesnoBrisanje_VracaStatusFalse()
        {
            // Arrange
            _zahtevRepositoryMock.Setup(x => x.Get(999)).Returns(new ZahtevZaUclanjenje());
            _zahtevRepositoryMock.Setup(x => x.Delete(999)).Returns(false);

            // Act
            var result = _zahtevBusiness.Delete(999);

            // Assert
            Assert.False(result.Status);
        }

        #endregion

        #region Get Method Tests

        [Fact]
        public void Get_PostojeciZahtev_VracaZahtev()
        {
            // Arrange
            var expectedZahtev = new ZahtevZaUclanjenje
            {
                ID_Zahteva = 1,
                ID_Radnika = 1,
                Ime = "Nikola",
                Prezime = "Nikolić",
                Email = "nikola@email.com"
            };

            _zahtevRepositoryMock.Setup(x => x.Get(1)).Returns(expectedZahtev);

            // Act
            var result = _zahtevBusiness.Get(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedZahtev.ID_Zahteva, result.ID_Zahteva);
            Assert.Equal(expectedZahtev.Ime, result.Ime);
        }

        [Fact]
        public void Get_NepostojeciZahtev_VracaNull()
        {
            // Arrange
            _zahtevRepositoryMock.Setup(x => x.Get(999)).Returns(new ZahtevZaUclanjenje());

            // Act
            var result = _zahtevBusiness.Get(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAll Method Tests

        [Fact]
        public void GetAll_PostojeZahtevi_VracaListuZahteva()
        {
            // Arrange
            var zahtevi = new List<ZahtevZaUclanjenje>
            {
                new ZahtevZaUclanjenje { ID_Zahteva = 1, Ime = "Nikola", Prezime = "Nikolić" },
                new ZahtevZaUclanjenje { ID_Zahteva = 2, Ime = "Milica", Prezime = "Milićević" }
            };

            _zahtevRepositoryMock.Setup(x => x.GetAll()).Returns(zahtevi);

            // Act
            var result = _zahtevBusiness.GetAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetAll_NemaZahteva_VracaPraznuListu()
        {
            // Arrange
            _zahtevRepositoryMock.Setup(x => x.GetAll()).Returns(new List<ZahtevZaUclanjenje>());

            // Act
            var result = _zahtevBusiness.GetAll();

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
            var zahtev = new ZahtevZaUclanjenje
            {
                ID_Zahteva = 1,
                ID_Radnika = 1,
                Ime = "Nikola",
                Prezime = "Nikolić Izmenjen",
                Email = "novi@email.com"
            };

            var existingZahtev = new ZahtevZaUclanjenje { ID_Zahteva = 1 };
            _zahtevRepositoryMock.Setup(x => x.Get(1)).Returns(existingZahtev);
            _zahtevRepositoryMock.Setup(x => x.Update(zahtev)).Returns(true);

            // Act
            var result = _zahtevBusiness.Update(zahtev);

            // Assert
            Assert.True(result.Status);
        }

        [Fact]
        public void Update_NeuspesnaIzmena_VracaStatusFalse()
        {
            // Arrange
            var zahtev = new ZahtevZaUclanjenje
            {
                ID_Zahteva = 999,
                Ime = "Test",
                Prezime = "Test"
            };

            _zahtevRepositoryMock.Setup(x => x.Get(999)).Returns(new ZahtevZaUclanjenje());

            // Act
            var result = _zahtevBusiness.Update(zahtev);

            // Assert
            Assert.False(result.Status);
        }

        #endregion

        #region GetByIdRadnika Method Tests

        [Fact]
        public void GetByIdRadnika_PostojeZahteviZaRadnika_VracaListu()
        {
            // Arrange
            var zahtevi = new List<ZahtevZaUclanjenje>
            {
                new ZahtevZaUclanjenje { ID_Zahteva = 1, ID_Radnika = 1, Ime = "Nikola" },
                new ZahtevZaUclanjenje { ID_Zahteva = 2, ID_Radnika = 1, Ime = "Milica" }
            };

            _zahtevRepositoryMock.Setup(x => x.GetByIdRadnika(1)).Returns(zahtevi);

            // Act
            var result = _zahtevBusiness.GetByIdRadnika(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, z => Assert.Equal(1, z.ID_Radnika));
        }

        [Fact]
        public void GetByIdRadnika_NemaZahteva_VracaPraznuListu()
        {
            // Arrange
            _zahtevRepositoryMock.Setup(x => x.GetByIdRadnika(999)).Returns(new List<ZahtevZaUclanjenje>());

            // Act
            var result = _zahtevBusiness.GetByIdRadnika(999);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}