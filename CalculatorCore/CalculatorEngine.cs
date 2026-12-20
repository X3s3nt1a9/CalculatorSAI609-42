namespace CalculatorCore;

public class CalculatorEngine
{
    public double Calculate(double a, string operation, double b)
    {
        switch (operation)
        {
            case "+":
                return Check(a + b);
            case "−":
                return Check(a - b);
            case "×":
                return Check(a * b);
            case "÷":
                if (b == 0)
                    throw new CalculationException("Деление на ноль");
                return Check(a / b);
            default:
                throw new CalculationException("Неизвестная операция: " + operation);
        }
    }

    public double Percent(double baseValue, double percent)
    {
        return Check(baseValue * percent / 100);
    }

    public double Square(double x)
    {
        return Check(x * x);
    }

    public double SquareRoot(double x)
    {
        if (x < 0)
            throw new CalculationException("Недопустимый ввод");
        return Math.Sqrt(x);
    }

    public double Reciprocal(double x)
    {
        if (x == 0)
            throw new CalculationException("Деление на ноль");
        return 1 / x;
    }

    private static double Check(double result)
    {
        if (double.IsInfinity(result) || double.IsNaN(result))
            throw new CalculationException("Переполнение");
        return result;
    }
}
