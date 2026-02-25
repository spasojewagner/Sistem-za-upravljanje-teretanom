using BusinessLayer.Impl;
using DAL.Abstract;
using Entities;
using Moq;

namespace UnitTest
{
    public class TrenerClanBusinessTests
    {
        private readonly Mock<ITrenerClanRepository> _trenerClanRepositoryMock;
        private readonly Mock<ITrenerRepository> _trenerRepositoryMock;
        private readonly Mock<IClanRepository> _clanRepositoryMock;
        private readonly TrenerClanBusiness _trenerClanBusiness;

        public TrenerClanBusinessTests()
        {
            _trenerClanRepositoryMock = new Mock<ITrenerClanRepository>();
            _trenerRepositoryMock = new Mock<ITrenerRepository>();
            _clanRepositoryMock = new Mock<IClanRepository>();

            _trenerClanBusiness = new TrenerClanBusiness(
                _trenerClanRepositoryMock.Object,
                _trenerRepositoryMock.Object,
                _clanRepositoryMock.Object
            );
        }

        #region Add Method Tests

        [Fact]
        public void Add_UspesnoDodavanje_VracaStatusTrue()
        {
            // Arrange
            int idTrenera = 1;
            int idClana = 1;

            var trener = new Trener { ID_Trainer = 1 };
            var clan = new Clan { ID_Clana = 1 };

            _trenerRepositoryMock.Setup(x => x.Get(1)).Returns(trener);
            _clanRepositoryMock.Setup(x => x.Get(1)).Returns(clan);
            _trenerClanRepositoryMock.Setup(x => x.Exists(idTrenera, idClana)).Returns(false);
            _trenerClanRepositoryMock.Setup(x => x.Add(idTrenera, idClana)).Returns(true);

            // Act
            var result = _trenerClanBusiness.Add(idTrenera, idClana);

            // Assert
            Assert.True(result.Status);
        }

        [Fact]
        public void Add_NeuspesnoDodavanje_VracaStatusFalse()
        {
            // Arrange
            int idTrenera = 1;
            int idClana = 999;

            var trener = new Trener { ID_Trainer = 1 };
            _trenerRepositoryMock.Setup(x => x.Get(1)).Returns(trener);
            _clanRepositoryMock.Setup(x => x.Get(999)).Returns(new Clan());

            // Act
            var result = _trenerClanBusiness.Add(idTrenera, idClana);

            // Assert
            Assert.False(result.Status);
        }

        #endregion

        #region Delete Method Tests

        [Fact]
        public void Delete_UspesnoBrisanje_VracaStatusTrue()
        {
            // Arrange
            int idTrenera = 1;
            int idClana = 1;

            _trenerClanRepositoryMock.Setup(x => x.Exists(idTrenera, idClana)).Returns(true);
            _trenerClanRepositoryMock.Setup(x => x.Delete(idTrenera, idClana)).Returns(true);

            // Act
            var result = _trenerClanBusiness.Delete(idTrenera, idClana);

            // Assert
            Assert.True(result.Status);
        }

        [Fact]
        public void Delete_NeuspesnoBrisanje_VracaStatusFalse()
        {
            // Arrange
            int idTrenera = 999;
            int idClana = 999;

            _trenerClanRepositoryMock.Setup(x => x.Exists(idTrenera, idClana)).Returns(false);

            // Act
            var result = _trenerClanBusiness.Delete(idTrenera, idClana);

            // Assert
            Assert.False(result.Status);
        }

        #endregion

        #region Exists Method Tests

        [Fact]
        public void Exists_VezaPostoji_VracaTrue()
        {
            // Arrange
            _trenerClanRepositoryMock.Setup(x => x.Exists(1, 1)).Returns(true);

            // Act
            var result = _trenerClanBusiness.Exists(1, 1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void Exists_VezaNePostoji_VracaFalse()
        {
            // Arrange
            _trenerClanRepositoryMock.Setup(x => x.Exists(999, 999)).Returns(false);

            // Act
            var result = _trenerClanBusiness.Exists(999, 999);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region GetClanoviByIdTrenera Method Tests

        [Fact]
        public void GetClanoviByIdTrenera_PostojeClanovi_VracaListuClanova()
        {
            // Arrange
            var clanovi = new List<Clan>
            {
                new Clan { ID_Clana = 1, Ime = "Marko", Prezime = "Markovic" },
                new Clan { ID_Clana = 2, Ime = "Ana", Prezime = "Anic" }
            };

            _trenerClanRepositoryMock.Setup(x => x.GetClanoviByIdTrenera(1)).Returns(clanovi);

            // Act
            var result = _trenerClanBusiness.GetClanoviByIdTrenera(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetClanoviByIdTrenera_NemaClanova_VracaPraznuListu()
        {
            // Arrange
            _trenerClanRepositoryMock.Setup(x => x.GetClanoviByIdTrenera(999)).Returns(new List<Clan>());

            // Act
            var result = _trenerClanBusiness.GetClanoviByIdTrenera(999);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetTreneriByIdClana Method Tests

        [Fact]
        public void GetTreneriByIdClana_PostojeTreneri_VracaListuTrenera()
        {
            // Arrange
            var treneri = new List<Trener>
            {
                new Trener { ID_Trainer = 1, Ime_Prezime = "Marko Markovic", Specijalizacija = "Fitnes" },
                new Trener { ID_Trainer = 2, Ime_Prezime = "Ana Anic", Specijalizacija = "Yoga" }
            };

            _trenerClanRepositoryMock.Setup(x => x.GetTreneriByIdClana(1)).Returns(treneri);

            // Act
            var result = _trenerClanBusiness.GetTreneriByIdClana(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetTreneriByIdClana_NemaTrenera_VracaPraznuListu()
        {
            // Arrange
            _trenerClanRepositoryMock.Setup(x => x.GetTreneriByIdClana(999)).Returns(new List<Trener>());

            // Act
            var result = _trenerClanBusiness.GetTreneriByIdClana(999);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}