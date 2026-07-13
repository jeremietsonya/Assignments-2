using System;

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
}
