using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CalculatorCore;
public static class DisplayConstants
{
    public const string Zero = "0";
    public const string Error = "Error";
}

public class CalculationException : Exception
{
    public CalculationException(string message) : base(message)
    {
    }
}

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

public partial class MemoryItem : ObservableObject
{
    [ObservableProperty]
    private double _value;

    public MemoryItem(double value)
    {
        _value = value;
    }
}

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

public interface ICalculatorViewModel : INotifyPropertyChanged
{
    string DisplayText { get; }

    ObservableCollection<HistoryItem> History { get; }
    ObservableCollection<MemoryItem> Memory { get; }

    IRelayCommand<string> InputCommand { get; }

    IRelayCommand<HistoryItem?> RecallHistoryCommand { get; }

    IRelayCommand MemoryStoreCommand { get; }
    IRelayCommand<MemoryItem?> RecallMemoryCommand { get; }
    IRelayCommand<MemoryItem?> MemoryAddCommand { get; }
    IRelayCommand<MemoryItem?> MemorySubtractCommand { get; }
    IRelayCommand<MemoryItem?> MemoryClearCommand { get; }
}

public partial class CalculatorViewModel : ObservableObject, ICalculatorViewModel
{
    private const int MaxLength = 16;

    private readonly CalculatorEngine _engine = new CalculatorEngine();

    private double _firstNumber;
    private string? _pendingOperation;
    private bool _isNewInput = true;
    private string? _lastOperation;
    private double _lastOperand;
    private bool _isErrorState;

    [ObservableProperty]
    private string _displayText = DisplayConstants.Zero;

    public ObservableCollection<HistoryItem> History { get; } = new();
    public ObservableCollection<MemoryItem> Memory { get; } = new();

    private double CurrentNumber => double.Parse(DisplayText, CultureInfo.InvariantCulture);

    [RelayCommand]
    private void Input(string key)
    {
        if (_isErrorState && key != "C" && key != "CE")
            return;

        try
        {
            switch (key)
            {
                case ".": InputDot(); break;

                case "+":
                case "−":
                case "×":
                case "÷":
                    InputOperation(key);
                    break;

                case "=": InputEquals(); break;
                case "C": Clear(); break;
                case "CE": ClearEntry(); break;
                case "⌫": Backspace(); break;
                case "±": ToggleSign(); break;
                case "%": Percent(); break;

                case "1/x": ApplyUnary("1/({0})", _engine.Reciprocal); break;
                case "x²": ApplyUnary("sqr({0})", _engine.Square); break;
                case "√": ApplyUnary("√({0})", _engine.SquareRoot); break;

                default:
                    if (key.Length == 1 && char.IsAsciiDigit(key[0]))
                        InputDigit(key);
                    break;
            }
        }
        catch (CalculationException)
        {
            ShowError();
        }
    }

    private void InputDigit(string digit)
    {
        if (_isNewInput || DisplayText == DisplayConstants.Zero)
            DisplayText = digit;
        else if (DisplayText.Length < MaxLength)
            DisplayText += digit;

        _isNewInput = false;
    }

    private void InputDot()
    {
        if (_isNewInput)
        {
            DisplayText = "0.";
            _isNewInput = false;
        }
        else if (!DisplayText.Contains('.'))
        {
            DisplayText += ".";
        }
    }

    private void Backspace()
    {
        if (_isNewInput) return;

        DisplayText = DisplayText.Substring(0, DisplayText.Length - 1);
        if (DisplayText == "" || DisplayText == "-")
            DisplayText = DisplayConstants.Zero;
    }

    private void ToggleSign()
    {
        if (CurrentNumber == 0) return;

        DisplayText = DisplayText.StartsWith("-")
            ? DisplayText.Substring(1)
            : "-" + DisplayText;
    }

    private void InputOperation(string operation)
    {
        if (_pendingOperation == null)
        {
            _firstNumber = CurrentNumber;
        }
        else if (!_isNewInput)
        {
            _firstNumber = _engine.Calculate(_firstNumber, _pendingOperation, CurrentNumber);
        }

        DisplayText = ToText(_firstNumber);
        _pendingOperation = operation;
        _isNewInput = true;
    }

    private void InputEquals()
    {
        double left;

        if (_pendingOperation != null)
        {
            left = _firstNumber;
            _lastOperation = _pendingOperation;
            _lastOperand = CurrentNumber;
        }
        else if (_lastOperation != null)
        {
            left = CurrentNumber;
        }
        else
        {
            return;
        }

        double result = _engine.Calculate(left, _lastOperation, _lastOperand);

        string expression = $"{ToText(left)} {_lastOperation} {ToText(_lastOperand)} =";
        DisplayText = ToText(result);
        History.Insert(0, new HistoryItem(expression, DisplayText));

        _pendingOperation = null;
        _isNewInput = true;
    }

    private void Percent()
    {
        double value = _pendingOperation == null
            ? 0
            : _engine.Percent(_firstNumber, CurrentNumber);

        DisplayText = ToText(value);
        _isNewInput = true;
    }

    private void ApplyUnary(string expressionTemplate, Func<double, double> function)
    {
        double value = CurrentNumber;
        double result = function(value);

        DisplayText = ToText(result);
        History.Insert(0, new HistoryItem(string.Format(expressionTemplate, ToText(value)), DisplayText));
        _isNewInput = true;
    }

    private void Clear()
    {
        DisplayText = DisplayConstants.Zero;
        _firstNumber = 0;
        _pendingOperation = null;
        _lastOperation = null;
        _lastOperand = 0;
        _isNewInput = true;
        _isErrorState = false;
    }

    private void ClearEntry()
    {
        if (_isErrorState)
        {
            Clear();
            return;
        }

        DisplayText = DisplayConstants.Zero;
        _isNewInput = true;
    }

    private void ShowError()
    {
        _isErrorState = true;
        _pendingOperation = null;
        _lastOperation = null;
        DisplayText = DisplayConstants.Error;
    }

    [RelayCommand]
    private void RecallHistory(HistoryItem? item)
    {
        if (item == null || _isErrorState) return;

        DisplayText = item.Result;
        _isNewInput = true;
    }

    [RelayCommand]
    private void MemoryStore()
    {
        if (_isErrorState) return;

        Memory.Insert(0, new MemoryItem(CurrentNumber));
        _isNewInput = true;
    }

    [RelayCommand]
    private void RecallMemory(MemoryItem? item)
    {
        item ??= Memory.FirstOrDefault();
        if (item == null || _isErrorState) return;

        DisplayText = ToText(item.Value);
        _isNewInput = true;
    }

    [RelayCommand]
    private void MemoryAdd(MemoryItem? item)
    {
        if (_isErrorState) return;

        item ??= Memory.FirstOrDefault();
        if (item == null)
            Memory.Insert(0, new MemoryItem(CurrentNumber));
        else
            item.Value += CurrentNumber;

        _isNewInput = true;
    }

    [RelayCommand]
    private void MemorySubtract(MemoryItem? item)
    {
        if (_isErrorState) return;

        item ??= Memory.FirstOrDefault();
        if (item == null)
            Memory.Insert(0, new MemoryItem(-CurrentNumber));
        else
            item.Value -= CurrentNumber;

        _isNewInput = true;
    }

    [RelayCommand]
    private void MemoryClear(MemoryItem? item)
    {
        if (item == null)
            Memory.Clear();
        else
            Memory.Remove(item);
    }

    private static string ToText(double value)
    {
        if (value == 0) return DisplayConstants.Zero;
        return value.ToString("G15", CultureInfo.InvariantCulture);
    }
}
