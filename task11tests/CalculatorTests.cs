using Xunit;

public class CalculatorTests
{
    private readonly ICalculator calculator = Calculator.Create();

    [Fact]
    public void Add_ShouldReturnCorrectResult()
    {
        Assert.Equal(5, calculator.Add(2, 3));
    }
    [Fact]
    public void Minus_ShouldReturnCorrectResult()
    {
        Assert.Equal(3, calculator.Minus(5, 2));
    }
    [Fact]
    public void Mul_ShouldReturnCorrectResult()
    {
        Assert.Equal(20, calculator.Mul(4, 5));
    }
    [Fact]
    public void Div_ShouldReturnCorrectResult()
    {
        Assert.Equal(5, calculator.Div(20, 4));
    }
}