using Calculator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Runtime.InteropServices;

namespace MsTestCalculator
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestIfSumWorkProperlyWithPositiveNumbers()
        {
            //Arage
            double number1 = 4;
            double number2 = 2.3;
            CalculatorClass myCalc = new CalculatorClass();

            //Act
            double result = myCalc.Sum(number1, number2);

            //Assert
            Assert.AreEqual(6.3, result, "ne smqta ok + chisla");
        }
        [TestMethod]
        public void TestIfSumWorkProperlyWithNegativeNumbers()
        {
            //Arage
            double number1 = -4;
            double number2 = -2.5;
            CalculatorClass myCalc = new CalculatorClass();

            //Act
            double result = myCalc.Sum(number1, number2);

            //Assert
            Assert.AreEqual(-6.5, result, "ne smqta ok + chisla");
        }
        [TestMethod]
        public void TestIfSumWorkProperlyWithNegativeAnd0Numbers()
        {
            //Arage
            double number1 = -4;
            double number2 = 0;
            CalculatorClass myCalc = new CalculatorClass();

            //Act
            double result = myCalc.Sum(number1, number2);

            //Assert
            Assert.AreEqual(-4, result, "ne smqta ok + chisla");
        }
        [TestMethod]
        public void TestIfSumWorkProperlyWithPositiveAnd0Numbers()
        {
            //Arage
            double number1 = 4;
            double number2 = 0;
            CalculatorClass myCalc = new CalculatorClass();

            //Act
            double result = myCalc.Sum(number1, number2);

            //Assert
            Assert.AreEqual(4, result, "ne smqta ok + chisla");
        }
    }
}
