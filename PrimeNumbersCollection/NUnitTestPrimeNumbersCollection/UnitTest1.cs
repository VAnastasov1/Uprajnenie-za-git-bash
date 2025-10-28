
using PrimeNumbersCollection;
namespace NUnitTestPrimeNumbersCollection
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void TestFindPrimeNumbers()
        {
            //Arrange
            PrimeNumbers sito = new PrimeNumbers();
            //Act

            //Assert

            List<int> iput = new List<int> { 10, -33, 15, 11, -11 };
            List<int> expected = new List<int> {11, -11};
            Assert.AreEqual(expected, sito.FindPrimeNumbers(iput));
        }
    }
}