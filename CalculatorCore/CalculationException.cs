namespace CalculatorCore;

/// <summary>Ошибка вычисления: деление на ноль, корень из отрицательного числа и т.п.</summary>
public class CalculationException : Exception
{
    public CalculationException(string message) : base(message)
    {
    }
}
