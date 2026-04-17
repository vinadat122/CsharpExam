using System;

namespace Exercise2
{
    class Program
    {
        static void Main(string[] args)
        {
            Tiger tiger = new Tiger(100, "tiger");
            Lion lion = new Lion(200, "lion");

            tiger.Show();
            lion.Show();
        }
    }
}