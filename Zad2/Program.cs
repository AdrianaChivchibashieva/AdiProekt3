namespace Zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[30];

            int positiveSum = 0;
            int zeroCount = 0;
            int minElement = int.MaxValue;
            int maxElement = int.MinValue;

            Console.WriteLine("Enter 30 numbers:");
            for (int i = 0; i < 30; i++)
            {
                numbers[i] = int.Parse(Console.ReadLine());

                if (numbers[i] > 0)
                {
                    positiveSum += numbers[i];
                }

                if (numbers[i] == 0)
                {
                    zeroCount++;
                }

                if (numbers[i] < minElement) minElement = numbers[i];
                if (numbers[i] > maxElement) maxElement = numbers[i];
            }

            Console.WriteLine($"Сума на положителните елементи: {positiveSum}");
            Console.WriteLine($"Брой на нулевите елементи: {zeroCount}");
            Console.WriteLine($"Най-малък елемент: {minElement}");
            Console.WriteLine($"Най-голям елемент: {maxElement}");
        }
    }
}
