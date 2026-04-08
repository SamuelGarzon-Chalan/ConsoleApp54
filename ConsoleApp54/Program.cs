using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter starting number: ");
        int startNumber = int.Parse(Console.ReadLine());

        Countdown(startNumber);
    }

    static void Countdown(int number)
    {
        Console.WriteLine(number);

        if (number == 0)
        {
            Console.WriteLine("Blast Off!");
            return;
        }

        Countdown(number - 1);
    }
}