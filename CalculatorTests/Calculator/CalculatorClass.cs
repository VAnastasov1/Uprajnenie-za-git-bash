using System;

namespace Calculator
{
    public class CalculatorClass
    {
        public double Substract(double number1, double number2)
        {
            return number1 - number2;
        }

        public double Sum(double number1, double number2)
        {
            return number2 + number1;
        }

        public double Multiply(double number1, double number2)
        {
            return number2 * number1;
        }

        public double Divide(double number1, double number2)
        {
            if(number2 == 0)
            {
              throw new DivideByZeroException("Деление на 0 не е позволено!");
            }
            return number2 / number1;
        }
    }
}