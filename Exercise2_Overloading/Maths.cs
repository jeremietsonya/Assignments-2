using System;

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
