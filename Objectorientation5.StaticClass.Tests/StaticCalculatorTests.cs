using StaticCalculator = Objectorientation5.StaticClass.Calculator;

namespace Objectorientation5.StaticClass.Tests
{
    public class StaticCalculatorTests
    {
        [Fact]
        public void Add_ReturnsSum()
        {
            var actual = StaticCalculator.Add(2, 3);

            Assert.Equal(5, actual);
        }

        [Fact]
        public void Subtract_ReturnsDifference()
        {
            var actual = StaticCalculator.Subtract(10, 4);

            Assert.Equal(6, actual);
        }

        [Fact]
        public void Multiply_ReturnsProduct()
        {
            var actual = StaticCalculator.Multiply(6, 7);

            Assert.Equal(42, actual);
        }

        [Fact]
        public void Divide_ReturnsQuotient()
        {
            var actual = StaticCalculator.Divide(20, 5);

            Assert.Equal(4, actual);
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            Assert.Throws<DivideByZeroException>(() => StaticCalculator.Divide(20, 0));
        }
    }
}
