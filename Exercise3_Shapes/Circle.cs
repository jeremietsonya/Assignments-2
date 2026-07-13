using System;

namespace ShapesApp
{
    // Circle inherits from Shape
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(int id, string color, double radius)
            : base(id, "Circle", color)
        {
            Radius = radius;
        }

        // Area = PI * r^2
        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
