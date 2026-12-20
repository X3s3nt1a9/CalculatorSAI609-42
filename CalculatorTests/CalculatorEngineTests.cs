using CalculatorCore;

namespace CalculatorTests;

[TestClass]
public sealed class CalculatorEngineTests
{
    private readonly CalculatorEngine _engine = new();

    [TestMethod]
    [DataRow(5.0, "+", 3.0, 8.0)]
    [DataRow(5.0, "−", 3.0, 2.0)]
    [DataRow(5.0, "×", 3.0, 15.0)]
    [DataRow(6.0, "÷", 3.0, 2.0)]
    public void Calculate_BasicOperations_ReturnsResult(double a, string operation, double b, double expected)
    {
        var result = _engine.Calculate(a, operation, b);

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void Calculate_DivideByZero_ThrowsCalculationException()
    {
        Assert.ThrowsExactly<CalculationException>(() => _engine.Calculate(5, "÷", 0));
    }

    [TestMethod]
    public void Calculate_UnknownOperation_ThrowsCalculationException()
    {
        Assert.ThrowsExactly<CalculationException>(() => _engine.Calculate(5, "?", 3));
    }

    [TestMethod]
    public void Calculate_Overflow_ThrowsCalculationException()
    {
        Assert.ThrowsExactly<CalculationException>(() => _engine.Calculate(double.MaxValue, "×", 2));
    }

    [TestMethod]
    public void SquareRoot_NegativeNumber_ThrowsCalculationException()
    {
        Assert.ThrowsExactly<CalculationException>(() => _engine.SquareRoot(-1));
    }

    [TestMethod]
    public void Reciprocal_Zero_ThrowsCalculationException()
    {
        Assert.ThrowsExactly<CalculationException>(() => _engine.Reciprocal(0));
    }

    [TestMethod]
    public void Percent_TenPercentOfTwoHundred_ReturnsTwenty()
    {
        Assert.AreEqual(20.0, _engine.Percent(200, 10));
    }
}
