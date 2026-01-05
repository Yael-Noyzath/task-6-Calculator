using Xunit;
using System;
using Calculator;

namespace CalculatorTests
{
    public class CalculatorUnitTests
    {

        [Theory]
        [InlineData("-10-5", -15)]
        [InlineData("2*3", 6)]
        [InlineData("1 + 2 * 6", 13)]
        [InlineData(" 1 + 2 + 1 ", 4)]
        [InlineData("10-3*2", 4)]
        [InlineData("10/2+5", 10)]
        [InlineData("1+2*6", 13)]
        public void Evaluate_ValidExpressions_ReturnsCorrectResult(string expression, int expected)
        {
            var calc = new Calculator.Calculator();
            double result = calc.Calculate(expression);
            Assert.Equal(expected, result);
        }
        [Fact]
        public void Calculate_DivisionByZero_ThrowsException()
        {
            var calc = new Calculator.Calculator();

            Assert.Throws<DivideByZeroException>(() =>
                calc.Calculate("8/0")
            );
        }

        [Fact]
        public void Calculate_InvalidExpression_ThrowsException()
        {
            var calc = new Calculator.Calculator();

            Assert.Throws<Exception>(() =>
                calc.Calculate("1++2")
            );
        }
    }
}
