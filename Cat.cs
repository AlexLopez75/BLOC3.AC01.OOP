using System;

namespace BLOC3.AC1.OOP
{
    public class Cat : AAnimal
    {
        private const string NAME = "NoName";
        private const string BREED  = "NoBreed";
        private const string FAVFOOD = "NoFavouriteFood";

        public string Name { get; set; }
        public override int Age { get; set; }
        public override string Type { get; set; }
        public string Breed { get; set; }
        public string FavFood { get; set; }

        public override string MakeMeowSound() { return "Meow"; }
        public string Play() { return "Playing..."; }
        public string Wash() { return "Washing..."; }
        public override string Eat() { return "Eating..."; }
        public string Hunt() { return "Hunting..."; }

        public Cat(string name, int age, string type, string breed, string favFood)
        {
            this.Name = name;
            this.Age = age;
            this.Type = type;
            this.Breed = breed;
            this.FavFood = favFood;
        }
        public Cat(string breed) : this(NAME, AGE, TYPE, "Orange", FAVFOOD) { }

        public Cat() : this(NAME, AGE, TYPE, BREED, FAVFOOD) { }

        public override string GetInfo()
        {
            return $"Name: {Name}, Age: {Age}, Type: {Type}, Breed: {Breed}, Favourite Food: {FavFood}";
        }

    }
}
