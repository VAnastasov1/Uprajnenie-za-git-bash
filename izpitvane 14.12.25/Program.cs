using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace izpitvane_14._12._25
{
    internal class Program
    {
          //Качете тук Solution, който съдержа 1 метод IsPositive(number) -> true / false  
          ///0 е положително число => true
          //и
          //един тест NUnit test Project с методи за тестване на IsPositive -метода

        static void Main(string[] args)
        {
            Console.Write("Въведи число 1:");
            double number1 = double.Parse(Console.ReadLine());
            PositiveNum myClass = new PositiveNum();

            Console.WriteLine($"Chisloto e :{myClass.IsPositiveNum1(number1)}");

        }
    }
}
