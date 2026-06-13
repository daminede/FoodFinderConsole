using System;
using System.Collections.Generic;
using System.Text;

namespace FoodFinderConsole
{
    public class FavoriteManager
    {
        private List<Restaurant> _favorites = new List<Restaurant>();
        private int _nextId = 1;

        public void Add(string name, string cuisine, string address, double rating)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Numele nu poate fi gol.");
            if (rating < 1 || rating > 5)
                throw new ArgumentException("Rating-ul trebuie sa fie intre 1 si 5.");

            _favorites.Add(new Restaurant
            {
                Id = _nextId++,
                Name = name,
                Cuisine = cuisine,
                Address = address,
                Rating = rating
            });
        }

        public bool Delete(int id)
        {
            var restaurant = _favorites.FirstOrDefault(r => r.Id == id);
            if (restaurant == null) return false;
            _favorites.Remove(restaurant);
            return true;
        }

        public List<Restaurant> GetAll()
        {
            return new List<Restaurant>(_favorites);
        }

        public List<Restaurant> Search(string keyword)
        {
            return _favorites
                .Where(r => r.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public int Count => _favorites.Count;
    }
}
