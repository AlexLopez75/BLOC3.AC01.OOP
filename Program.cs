using BLOC3.AC1.OOP;

namespace oop_activites
{
    public class Program
    {
        public static void Main()
        {
            Bike flavioAC10 = new Bike(40, "All Trait", 299.99);
            Console.WriteLine($"Flavio price: {flavioAC10.Price}");
            Console.WriteLine($"{flavioAC10.GetInfo()}");
            Bike pensorM500 = new Bike();
            Console.WriteLine($"Pensor weight: {pensorM500.Weight}");
            Console.WriteLine($"{pensorM500.GetInfo()}");

            Cat catOne = new Cat("Carlos", 5, "Cat", "Brown", "Salmon");
            Console.WriteLine(catOne.Play());
            Console.WriteLine(catOne.Eat());
            Console.WriteLine($"{catOne.GetInfo()}");
            Cat catTwo = new Cat();
            Console.WriteLine(catTwo.Hunt());
            Console.WriteLine(catTwo.Wash());
            Console.WriteLine($"{catTwo.GetInfo()}");
        }
    }
}