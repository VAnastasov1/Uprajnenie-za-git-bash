using Calculator;

namespace NUnitTestCalculator
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }
        [TestCase(20, 0)]
        [TestCase(-20, 0)]
        [TestCase(20.234, 0)]
        [TestCase(-20.324, 0)]
        // [Test]
        public void TestDivideByZeroThrowsExeption(double number1, double number2)
        {
            //Arrange
            CalculatorClass myCalc = new CalculatorClass();
            //Act
            double result = myCalc.Divide(number1, number2);
            //Assert
            Assert.Throws<DivideByZeroException>(() => myCalc.Divide(number1,result ), "ne hvyrli izklyuchenie");
        }
    }
}