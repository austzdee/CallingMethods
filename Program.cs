using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using CallingMethods;


class Program
{
    static void Main(string[] args)
    {
        // Display the menu
        Console.WriteLine("Hello! Choose the operation you want to perform:");
        Console.WriteLine("1. Addition (+1)");
        Console.WriteLine("2. Multiplication (×2)");
        Console.WriteLine("3. Subtraction (−3)");
        Console.WriteLine("4. Division (x ÷ x)");

        // Get operation choice
        Console.Write("Enter your choice (1–4): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        // Ask the user for the number to perform the operation on
        Console.Write("Enter a number to perform the operation on: ");
        int number = Convert.ToInt32(Console.ReadLine());

        // Variable to store result
        int result = 0;

        // Perform only the selected operation
        switch (choice)
        {
            case 1:
                result = MathMethods.MethodA(number);
                Console.WriteLine($"You chose Addition. Result: {result}");
                break;

            case 2:
                result = MathMethods.MethodB(number);
                Console.WriteLine($"You chose Multiplication. Result: {result}");
                break;

            case 3:
                result = MathMethods.MethodC(number);
                Console.WriteLine($"You chose Subtraction. Result: {result}");
                break;

            case 4:
                if (number == 0)
                {
                    Console.WriteLine("Cannot divide by zero!");
                }
                else
                {
                    result = MathMethods.MethodD(number);
                    Console.WriteLine($"You chose Division. Result: {result}");
                }
                break;

            default:
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
                break;
        }

        Console.ReadLine();
    }
}