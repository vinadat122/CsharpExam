using System;

namespace Exercise2
{
    public class BaseAnimal
    {
        protected string name;
        protected int weight;

        public BaseAnimal(int weight, string name)
        {
            this.weight = weight;
            this.name = name;
        }

        public void SetMe(int weight, string name)
        {
            this.weight = weight;
            this.name = name;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Name: {name}, Weight: {weight}");
        }
    }
}