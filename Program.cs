using BLOC3.AC1.OOP;

namespace oop_activites
{
    public class Program
    {
        public static void Main()
        {
            Bike flavioAC10 = new Bike(40, "All Trait", 299.99);
            Console.WriteLine($"{flavioAC10.GetInfo()}");
            Bike pensorM500 = new Bike();
            Console.WriteLine($"{pensorM500.GetInfo()}");
        }
    }
}