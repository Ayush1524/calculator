using System;
class Calculator
{
    static int Add(int a, int b)
    {
        return a + b;
    }
    static int Subtract(int a, int b)
    {
        return a - b;
    }
    static int Multiply(int a, int b)
    {
        return a * b;
    }
    static double Divide(int a, int b)
    {
        return (double)a / b;
    }
    static void Main()
    {
        Console.Write("Enter first number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter second number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Choose operation:1. Add , 2. Subtract , 3. Multiply , 4. Divide");
        Console.Write("Enter your choice: ");
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 1:
                Console.WriteLine("Result: " + Add(num1, num2));
                break;

            case 2:
                Console.WriteLine("Result: " + Subtract(num1, num2));
                break;

            case 3:
                Console.WriteLine("Result: " + Multiply(num1, num2));
                break;

            case 4:
                if (num2 != 0)
                    Console.WriteLine("Result: " + Divide(num1, num2));
                else
                    Console.WriteLine("Division by zero not allowed");
                break;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }
    }
}