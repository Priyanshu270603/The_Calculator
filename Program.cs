using System;
using System.Collections.Generic;
using System.Text;

namespace The_Calculator
{
    internal class The_Calculator
    {
        static void Main(string[] args)
        {
            decimal? num1, num2;
            char? op;

            try
            {
                Console.Write("Enter the first number: ");
                num1 = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Enter the second number: ");
                num2 = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Select the operator (+, -, *, /): ");
                op = Convert.ToChar(Console.ReadLine());

                switch (op)
                {
                    case '+':
                        Console.WriteLine("Addition of two numbers is: " + (num1 + num2));
                        break;

                    case '-':
                        Console.WriteLine("Subtraction of two numbers is: " + (num1 - num2));
                        break;

                    case '*':
                        Console.WriteLine("Multiplication of two numbers is: " + (num1 * num2));
                        break;

                    case '/':
                        if (num2 == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed.");
                        }
                        else
                        {
                            Console.WriteLine("Division of two numbers is: " + (num1 / num2));
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid operator selected.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numeric values.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }

        }
    }
}
