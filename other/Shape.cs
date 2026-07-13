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


namespace ShapesApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("===== Shape Area Calculator =====");
            Console.WriteLine("1. Circle");
            Console.WriteLine("2. Square");
            Console.Write("Select a shape (1-2): ");

            string choice = Console.ReadLine();
            Shape shape = null;

            switch (choice)
            {
                case "1":
                    Console.Write("Enter shape id: ");
                    int circleId = int.Parse(Console.ReadLine());
                    Console.Write("Enter color: ");
                    string circleColor = Console.ReadLine();
                    Console.Write("Enter radius: ");
                    double radius = double.Parse(Console.ReadLine());
                    shape = new Circle(circleId, circleColor, radius);
                    break;

                case "2":
                    Console.Write("Enter shape id: ");
                    int squareId = int.Parse(Console.ReadLine());
                    Console.Write("Enter color: ");
                    string squareColor = Console.ReadLine();
                    Console.Write("Enter side length: ");
                    double side = double.Parse(Console.ReadLine());
                    shape = new Square(squareId, squareColor, side);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please run again and select 1 or 2.");
                    return;
            }

            Console.WriteLine();
            shape.Display();
        }
    }