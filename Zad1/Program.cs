using System;

namespace Zad1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of elements in the array:");
            int n = int.Parse(Console.ReadLine());
            int[] array = new int[n];

            Console.WriteLine($"Enter {n} numbers");
            for (int i = 0; i < n; i++)
            {
                array[i] = int.Parse(Console.ReadLine());
            }

            Array.Reverse(array);

            Console.WriteLine("Reversed array:");
            Console.WriteLine(string.Join(" ", array));
        }
    }
}
