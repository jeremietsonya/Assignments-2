using System;

namespace MathsOverloading
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("===== Maths Overloading Demo =====");
            Console.WriteLine("1. Add(int, int)");
            Console.WriteLine("2. Add(decimal, decimal, decimal)");
            Console.WriteLine("3. Multiply(float, float)");
            Console.WriteLine("4. Multiply(float, float, float)");
            Console.Write("Select an option (1-4): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter first integer: ");
                    int i1 = int.Parse(Console.ReadLine());
                    Console.Write("Enter second integer: ");
                    int i2 = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {i1} + {i2} = {Maths.Add(i1, i2)}");
                    break;

                case "2":
                    Console.Write("Enter first decimal: ");
                    decimal d1 = decimal.Parse(Console.ReadLine());
                    Console.Write("Enter second decimal: ");
                    decimal d2 = decimal.Parse(Console.ReadLine());
                    Console.Write("Enter third decimal: ");
                    decimal d3 = decimal.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {d1} + {d2} + {d3} = {Maths.Add(d1, d2, d3)}");
                    break;

                case "3":
                    Console.Write("Enter first float: ");
                    float f1 = float.Parse(Console.ReadLine());
                    Console.Write("Enter second float: ");
                    float f2 = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {f1} * {f2} = {Maths.Multiply(f1, f2)}");
                    break;

                case "4":
                    Console.Write("Enter first float: ");
                    float m1 = float.Parse(Console.ReadLine());
                    Console.Write("Enter second float: ");
                    float m2 = float.Parse(Console.ReadLine());
                    Console.Write("Enter third float: ");
                    float m3 = float.Parse(Console.ReadLine());
                    Console.WriteLine($"Result: {m1} * {m2} * {m3} = {Maths.Multiply(m1, m2, m3)}");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please run again and select 1-4.");
                    break;
            }
        }
    }
}

namespace MathsOverloading
{
    public class Maths
    {
        // a. Add two integers
        public static int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // b. Add three decimals
        public static decimal Add(decimal num1, decimal num2, decimal num3)
        {
            return num1 + num2 + num3;
        }

        // c. Multiply two floats
        public static float Multiply(float num1, float num2)
        {
            return num1 * num2;
        }

        // d. Multiply three floats
        public static float Multiply(float num1, float num2, float num3)
        {
            return num1 * num2 * num3;
        }
    }
}
