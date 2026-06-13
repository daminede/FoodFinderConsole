using System;
using System.Collections.Generic;
using System.Text;

namespace FoodFinderConsole
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Cuisine { get; set; }
        public string Address { get; set; }
        public double Rating { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Name} | {Cuisine} | {Address} | Rating: {Rating}/5";
        }
    }
}