using System;

namespace BLOC3.AC1.OOP
{
    public abstract class AAnimal
    {
        protected const int AGE = 0;
        protected const string TYPE = "NoType";
        public abstract int Age { get; set; }
        public abstract string Type { get; set; }

        public abstract string MakeMeowSound();
        public abstract string Eat();

        private AAnimal(int age, string type)
        {
            this.Age = age;
            this.Type = type;
        }
        public AAnimal(int age) : this(age, TYPE) { }
        public AAnimal() : this(AGE, TYPE) { }
        virtual public string GetInfo()
        {
            return $"Age: {Age}, Type: {Type}";
        }
    }
}
