using System;
using System.Runtime.CompilerServices;

namespace BLOC3.AC1.OOP
{
    public class Bike
    {
        private const double WEIGHT = 0;
        private const string TYPE = "NoType";
        private const double PRICE = 0;

        public double Weight { get; set; }
        public string Type { get; set; }
        public double Price { get; set; }

        public Bike(double weight, string type, double price)
        {
            this.Weight = weight;
            this.Type = type;
            this.Price = price;
        }
        public Bike(double weight, string type) : this(weight, type, PRICE) { }
        public Bike() : this(WEIGHT, TYPE, PRICE) { }

        public string GetInfo()
        {
            return $"Weight: {Weight}, Type: {Type}, Price: {Price}"
            ;
        }

    }
}
