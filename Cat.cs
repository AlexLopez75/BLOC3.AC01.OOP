using System;

namespace BLOC3.AC1.OOP
{
    public class Cat
    {
        private const string NAME = "NoName";
        private const int AGE = 0;
        private const string BREED  = "NoBreed";
        private const string FAVFOOD = "NoFavouriteFood";

        public string Name { get; set; }
        public int Age { get; set; }
        public string Breed { get; set; }
        public string FavFood { get; set; }

        public string MakeMeowSound() { return "Meow"; }
        public string Play() { return "Playing..."; }
        public string Wash() { return "Washing..."; }
        public string Eat() { return "Eating..."; }
        public string Hunt() { return "Hunting..."; }

        public Cat(string name, int age, string breed, string favFood)
        {
            this.Name = name;
            this.Age = age;
            this.Breed = breed;
            this.FavFood = favFood;
        }
        public Cat(string breed) : this(NAME, AGE, "Orange", FAVFOOD) { }

        public Cat() : this(NAME, AGE, BREED, FAVFOOD) { }

        public string GetInfo()
        {
            return $"Name: {Name}, Age: {Age}, Breed: {Breed}, Favourite Food: {FavFood}";
        }

    }
}
