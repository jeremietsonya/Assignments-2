using System;

namespace ShapesApp
{
    // Square inherits from Shape
    public class Square : Shape
    {
        public double Side { get; set; }

        public Square(int id, string color, double side)
            : base(id, "Square", color)
        {
            Side = side;
        }

        // Area = side^2
        public override double CalculateArea()
        {
            return Side * Side;
        }
    }
}
