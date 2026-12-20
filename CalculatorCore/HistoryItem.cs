namespace CalculatorCore;

/// <summary>Одна запись истории: выражение и результат.</summary>
public class HistoryItem
{
    public string Expression { get; }
    public string Result { get; }

    public HistoryItem(string expression, string result)
    {
        Expression = expression;
        Result = result;
    }
}
