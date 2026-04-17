using System;

namespace GeometryExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Cylinder c = new Cylinder();

            Console.Write("Enter radius: ");
            c.Radius = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter height: ");
            c.Height = Convert.ToDouble(Console.ReadLine());

            c.Process();
            c.Result();
        }
    }
}