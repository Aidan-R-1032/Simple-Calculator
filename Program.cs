using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            string input;
            double num1;
            double num2;
            string operand;
            Console.WriteLine("Hello, welcome to the calculator program!");
            
            
            Console.WriteLine("Please enter your first number: ");
            input = Console.ReadLine();
            while (!double.TryParse(input, out num1))
            {
                Console.WriteLine("Invalid input, please enter a valid number: ");
                input = Console.ReadLine();
            }

            Console.WriteLine("Please enter your second number: ");
            input = Console.ReadLine();
            while (!double.TryParse(input, out num2))
            {
                Console.WriteLine("Invalid input, please enter a valid number: ");
                input = Console.ReadLine();
            }
            
            
            Console.WriteLine("What operation are you performing?");
            Console.WriteLine("Please enter a for addtion, s for subtraction, m for mulitplication, and d for division:");
            operand = Console.ReadLine();

            double result = int.MinValue;
            while (result == int.MinValue)
            {
                switch (operand)
                {
                    case "a":
                        result = num1 + num2;
                        break;
                    case "s":
                        result = num1 - num2;
                        break;
                    case "m":
                        result = num1 * num2;
                        break;
                    case "d":
                        result = num1 / num2;
                        break;
                    default:
                        Console.WriteLine("Invalid input, please try again.");
                        operand = Console.ReadLine();
                        break;
                }
            }
            Console.WriteLine("The answer is: " + result);
            Console.WriteLine("Press any key to exit the application:");
            Console.ReadKey();
        }
    }
}