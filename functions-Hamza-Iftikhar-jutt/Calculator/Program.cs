
using System;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Calculator ===");

            int operation = SelectOperation();

            double number1 = AskNumber("Enter the first number: ");
            double number2 = AskNumber("Enter the second number: ");

            double result = 0;

            switch (operation)
            {
                case 1:
                    result = Add(number1, number2);
                    break;

                case 2:
                    result = Subtract(number1, number2);
                    break;

                case 3:
                    result = Multiply(number1, number2);
                    break;

                case 4:
                    if (number2 == 0)
                    {
                        Console.WriteLine("Error: Cannot divide by zero.");
                        return;
                    }
                    result = Divide(number1, number2);
                    break;
            }

            PrintResult(result);
        }

        /// Asks the user to choose an operation:
        /// 1 = addition, 2 = subtraction, 3 = multiplication, 4 = division.
        /// Returns the chosen operation as an integer
        static int SelectOperation()
        {
            while (true)
            {
                Console.WriteLine("\nChoose an operation:");
                Console.WriteLine("1 - Addition");
                Console.WriteLine("2 - Subtraction");
                Console.WriteLine("3 - Multiplication");
                Console.WriteLine("4 - Division");
                Console.Write("Your choice: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4)
                    return choice;

                Console.WriteLine("Invalid choice. Enter a number between 1 and 4.");
            }
        }

        /// Asks the user for a number and validates the input.
        /// Returns a valid number.
        static double AskNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out double number))
                    return number;

                Console.WriteLine("Invalid number, please try again.");
            }
        }

        /// Returns the sum of two numbers.
        static double Add(double a, double b)
        {
            return a + b;
        }

        /// Returns the difference of two numbers.
        static double Subtract(double a, double b)
        {
            return a - b;
        }

        /// Returns the product of two numbers.
        static double Multiply(double a, double b)
        {
            return a * b;
        }

        /// Returns the result of dividing the first number by the second.
        static double Divide(double a, double b)
        {
            return a / b;
        }

        /// Prints the calculation result to the user.
        static void PrintResult(double result)
        {
            Console.WriteLine($"\nResult: {result}");
        }
    }
}
