using BLOC3.AC1.OOP;

namespace oop_activites
{
    public class Program
    {
        public static void Main()
        {
            Cat catOne = new Cat("Carlos", 5, "Brown", "Salmon");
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