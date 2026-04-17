using System;

namespace GeometryExample
{
    public class Cylinder
    {
        public double Radius { get; set; }
        public double Height { get; set; }

        public double BaseArea { get; set; }
        public double LateralArea { get; set; }
        public double TotalArea { get; set; }
        public double Volume { get; set; }

        public void Process()
        {
            BaseArea = Math.PI * Radius * Radius;
            LateralArea = 2 * Math.PI * Radius * Height;
            TotalArea = 2 * Math.PI * Radius * (Height + Radius);
            Volume = Math.PI * Radius * Radius * Height;
        }

        public void Result()
        {
            Console.WriteLine("\n--- Cylinder ---");
            Console.WriteLine($"Radius: {Radius}, Height: {Height}");
            Console.WriteLine($"Base: {BaseArea:F2}");
            Console.WriteLine($"Lateral: {LateralArea:F2}");
            Console.WriteLine($"Total: {TotalArea:F2}");
            Console.WriteLine($"Volume: {Volume:F2}");
        }
    }
}