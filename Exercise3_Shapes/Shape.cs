using System;

namespace ShapesApp
{
    // Abstract base class
    public abstract class Shape
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }

        protected Shape(int id, string name, string color)
        {
            Id = id;
            Name = name;
            Color = color;
        }

        // Every derived shape must provide its own area logic
        public abstract double CalculateArea();

        public virtual void Display()
        {
            Console.WriteLine($"Id: {Id} | Name: {Name} | Color: {Color} | Area: {CalculateArea():F2}");
        }
    }
}
