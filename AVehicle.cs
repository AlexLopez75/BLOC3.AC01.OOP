using System;

namespace BLOC3.AC1.OOP
{
    public abstract class AVehicle
    {
        protected const string TYPE = "NoType";
        public abstract string Type { get; set; }

        public AVehicle(string type)
        {
            this.Type = type;
        }
        public AVehicle() : this(TYPE) { }

        virtual public string GetInfo()
        {
            return $"Type: {Type}";
        }
    }
}
