namespace Exercise2
{
    public class Lion : BaseAnimal
    {
        public Lion(int weight, string name) : base(weight, name)
        {
        }

        public override void Show()
        {
            Console.WriteLine($"Name: {name}, Weight: {weight}");
        }
    }
}