using System;

class Program
{
    static void Main()
    {
        int a, b, choice;

        Console.Write("Enter First Number : ");
        a = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Second Number : ");
        b = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("1.Add");
        Console.WriteLine("2.Subtract");
        Console.WriteLine("3.Multiply");
        Console.WriteLine("4.Divide");

        Console.Write("Enter Your Choice : ");
        choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("Answer = " + (a + b));
                break;

            case 2:
                Console.WriteLine("Answer = " + (a - b));
                break;

            case 3:
                Console.WriteLine("Answer = " + (a * b));
                break;

            case 4:
                if (b != 0)
                    Console.WriteLine("Answer = " + (a / b));
                else
                    Console.WriteLine("Cannot Divide by Zero");
                break;

            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
    }
}