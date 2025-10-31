using ArithmeticLib;
namespace ArithmeticOpsTest
{
    public class ArithmeticTests
    {
        [Fact]
        public void Sum_ReturnsCorrectSum()
        {
            var arithmetic = new Arithmetic();
            int result = arithmetic.SumOfTwoNumbers(10, 2);
            Assert.Equal(12, result);
        }

        [Fact]
        public void Difference_ReturnsCorrectDifference()
        {
            var arithmetic = new Arithmetic();
            int result = arithmetic.DifferenceOfTwoNumbers(10, 2);
            Assert.Equal(8, result);
        }

        [Fact]
        public void Product_ReturnsCorrectProduct()
        {
            var arithmetic = new Arithmetic();
            int result = arithmetic.ProductOfTwoNumbers(10, 2);
            Assert.Equal(20, result);
        }

        [Fact]
        public void Division_ReturnsCorrectQuotient()
        {
            var arithmetic = new Arithmetic();
            int result = arithmetic.DivisionOfTwoNumbers(10, 2);
            Assert.Equal(5, result);
        }
    }
}