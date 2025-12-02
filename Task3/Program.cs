using System;

class Program
{
    
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int num in numbers)
        {
            if (condition(num))
            {
                Console.WriteLine(num);
            }
        }
    }

    static void Main()
    {
        int[] values = { 3, 6, 12, 9, 20, 5, 14 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(values, n => n % 2 == 0);

        Console.WriteLine("\nNumbers Greater Than 10:");
        ProcessNumbers(values, n => n > 10);
    }
}