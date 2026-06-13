using FoodFinderConsole;

namespace FoodFinderConsole.Tests
{
    public class FavoriteManagerTests
    {
        private FavoriteManager _manager;

        public FavoriteManagerTests()
        {
            _manager = new FavoriteManager();
        }

        [Fact]
        public void Add_ValidRestaurant_IncreasesCount()
        {
            _manager.Add("Caru cu Bere", "Romanesc", "Str. Stavropoleos 3", 4.7);
            Assert.Equal(1, _manager.Count);
        }

        [Fact]
        public void Add_EmptyName_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _manager.Add("", "Romanesc", "Adresa", 4.0));
        }

        [Fact]
        public void Add_InvalidRating_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _manager.Add("Test", "Romanesc", "Adresa", 6.0));
        }

        [Fact]
        public void Delete_ExistingId_ReturnsTrue()
        {
            _manager.Add("Lacrimi si Sfinti", "Fusion", "Str. Episcopiei 1", 4.6);
            bool result = _manager.Delete(1);
            Assert.True(result);
            Assert.Equal(0, _manager.Count);
        }

        [Fact]
        public void Delete_NonExistingId_ReturnsFalse()
        {
            bool result = _manager.Delete(999);
            Assert.False(result);
        }

        [Fact]
        public void Search_ExistingKeyword_ReturnsResults()
        {
            _manager.Add("Caru cu Bere", "Romanesc", "Str. Stavropoleos 3", 4.7);
            _manager.Add("Pizza Hut", "Pizza", "Bd. Balcescu 22", 4.1);

            var results = _manager.Search("caru");
            Assert.Single(results);
            Assert.Equal("Caru cu Bere", results[0].Name);
        }

        [Fact]
        public void Search_NonExistingKeyword_ReturnsEmpty()
        {
            _manager.Add("Caru cu Bere", "Romanesc", "Str. Stavropoleos 3", 4.7);
            var results = _manager.Search("sushi");
            Assert.Empty(results);
        }

        [Fact]
        public void GetAll_ReturnsAllRestaurants()
        {
            _manager.Add("Restaurant 1", "Romanesc", "Adresa 1", 4.0);
            _manager.Add("Restaurant 2", "Italian", "Adresa 2", 4.5);
            Assert.Equal(2, _manager.GetAll().Count);
        }
    }
}