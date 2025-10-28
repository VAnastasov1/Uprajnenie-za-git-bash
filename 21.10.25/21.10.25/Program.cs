using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21._10._25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Въведи 20 числа:");
            int n = 20;// int.Parse(Console.ReadLine());
                       
            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Въведи число: ");
                numbers[i] = int.Parse(Console.ReadLine());

            }
            int counter = 0;
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == 0)
                {
                    counter++;
                }
                else
                {
                    sum = sum + numbers[i];
                }
            }
            Console.WriteLine($"Sumata na nenulevi chisla e: {sum} ");
            Console.WriteLine("Broqt na nulevite chisla e: " + counter);
        }
    }
}
