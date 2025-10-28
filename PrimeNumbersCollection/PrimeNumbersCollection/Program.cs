namespace PrimeNumbersCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Влиза списък от числа и програмата връща само простите числа 
            Console.Write("input numbers:");
            List<int> list = Console.ReadLine().Split(" ").Select(int.Parse).ToList();

            PrimeNumbers sito = new PrimeNumbers();
            List<int> resultPrimeNumbers = sito.FindPrimeNumbers(list);
            foreach (int item in resultPrimeNumbers)
            {
                Console.Write($"{item}, ");
            }
            Console.WriteLine();
            //Console.WriteLine(string.Join(", ",resultPrimeNumbers));

        }
    }
}
