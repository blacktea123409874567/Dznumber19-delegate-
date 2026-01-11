using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ__19
{
    public class Calculator
    {
        public delegate double Operation(double a, double b);

        public static double Add(double a, double b) => a + b;
        public static double Subtract(double a, double b) => a - b;
        public static double Multiply(double a, double b) => a * b;
        public static double Divide(double a, double b) => b != 0 ? a / b : throw new DivideByZeroException();

        public static void ExecuteAndPrint(Operation operation, double a, double b)
        {
            double result = operation(a, b);
            Console.WriteLine($"Результат: {result}");
        }
    }
}
