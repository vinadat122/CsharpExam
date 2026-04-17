namespace Exercise2
{
    public class Tiger : BaseAnimal
    {
        public Tiger(int weight, string name) : base(weight, name)
        {
        }

        public override void Show()
        {
            Console.WriteLine($"Name: {name}, Weight: {weight}");
        }
    }
}