using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CalculatorCore;

/// <summary>
/// Всё, что видит View. Команды объявлены типами IRelayCommand,
/// потому что именно такие свойства создаёт CommunityToolkit.Mvvm.
/// </summary>
public interface ICalculatorViewModel : INotifyPropertyChanged
{
    string DisplayText { get; }

    ObservableCollection<HistoryItem> History { get; }
    ObservableCollection<MemoryItem> Memory { get; }

    // Единая команда для всех кнопок калькулятора: цифры, операции, =, C, CE и т.д.
    IRelayCommand<string> InputCommand { get; }

    // История
    IRelayCommand<HistoryItem?> RecallHistoryCommand { get; }

    // Память. Если параметр null — команда работает с верхней ячейкой памяти.
    IRelayCommand MemoryStoreCommand { get; }
    IRelayCommand<MemoryItem?> RecallMemoryCommand { get; }
    IRelayCommand<MemoryItem?> MemoryAddCommand { get; }
    IRelayCommand<MemoryItem?> MemorySubtractCommand { get; }
    IRelayCommand<MemoryItem?> MemoryClearCommand { get; }
}

// ============================================================
//  ViewModel
// ============================================================

public partial class CalculatorViewModel : ObservableObject, ICalculatorViewModel
{
    private const int MaxLength = 16; // максимум символов в вводимом числе

    private readonly CalculatorEngine _engine = new CalculatorEngine();

    // ----- Состояние калькулятора -----
    private double _firstNumber;       // левый операнд (то, что было до нажатия операции)
    private string? _pendingOperation;  // операция, которая ждёт второго числа (или null)
    private bool _isNewInput = true;   // true: следующая цифра начнёт ввод нового числа
    private string? _lastOperation;     // последняя выполненная операция (для повторного «=»)
    private double _lastOperand;       // её правый операнд
    private bool _isErrorState;        // true: на дисплее ошибка, работают только C и CE

    [ObservableProperty]
    private string _displayText = DisplayConstants.Zero;

    public ObservableCollection<HistoryItem> History { get; } = new();
    public ObservableCollection<MemoryItem> Memory { get; } = new();

    // Число, которое сейчас на дисплее.
    private double CurrentNumber => double.Parse(DisplayText, CultureInfo.InvariantCulture);

    // ========================================================
    //  Главная команда: все кнопки калькулятора
    // ========================================================
    [RelayCommand]
    private void Input(string key)
    {
        // В состоянии ошибки работают только C и CE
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
                    // всё остальное — цифры 0..9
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

    // ========================================================
    //  Ввод чисел
    // ========================================================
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
        if (_isNewInput) return; // результат стирать по символам нельзя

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

    // ========================================================
    //  Операции и «=»
    // ========================================================
    private void InputOperation(string operation)
    {
        if (_pendingOperation == null)
        {
            // первая операция: запоминаем число с дисплея
            _firstNumber = CurrentNumber;
        }
        else if (!_isNewInput)
        {
            // цепочка 2 + 3 × ...: сначала считаем 2 + 3
            _firstNumber = _engine.Calculate(_firstNumber, _pendingOperation, CurrentNumber);
        }
        // (если операцию нажали дважды подряд — просто заменяем её)

        DisplayText = ToText(_firstNumber);
        _pendingOperation = operation;
        _isNewInput = true;
    }

    private void InputEquals()
    {
        double left;

        if (_pendingOperation != null)
        {
            // обычное «=»: 5 + 3 =
            left = _firstNumber;
            _lastOperation = _pendingOperation;
            _lastOperand = CurrentNumber;
        }
        else if (_lastOperation != null)
        {
            // повторное «=»: повторяем последнюю операцию над текущим числом
            left = CurrentNumber;
        }
        else
        {
            return; // считать нечего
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
        // 200 + 10 %  →  10 % от 200 = 20. Без операции результат 0 (как в Windows).
        double value = _pendingOperation == null
            ? 0
            : _engine.Percent(_firstNumber, CurrentNumber);

        DisplayText = ToText(value);
        _isNewInput = true;
    }

    // Операции над одним числом: 1/x, x², √
    private void ApplyUnary(string expressionTemplate, Func<double, double> function)
    {
        double value = CurrentNumber;
        double result = function(value);

        DisplayText = ToText(result);
        History.Insert(0, new HistoryItem(string.Format(expressionTemplate, ToText(value)), DisplayText));
        _isNewInput = true;
    }

    // ========================================================
    //  Сброс и ошибка
    // ========================================================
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

    // ========================================================
    //  История
    // ========================================================
    [RelayCommand]
    private void RecallHistory(HistoryItem? item)
    {
        if (item == null || _isErrorState) return;

        DisplayText = item.Result;
        _isNewInput = true;
    }

    // ========================================================
    //  Память (параметр null = верхняя ячейка)
    // ========================================================
    [RelayCommand]
    private void MemoryStore() // MS
    {
        if (_isErrorState) return;

        Memory.Insert(0, new MemoryItem(CurrentNumber));
        _isNewInput = true;
    }

    [RelayCommand]
    private void RecallMemory(MemoryItem? item) // MR
    {
        item ??= Memory.FirstOrDefault();
        if (item == null || _isErrorState) return;

        DisplayText = ToText(item.Value);
        _isNewInput = true;
    }

    [RelayCommand]
    private void MemoryAdd(MemoryItem? item) // M+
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
    private void MemorySubtract(MemoryItem? item) // M−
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
    private void MemoryClear(MemoryItem? item) // MC
    {
        if (item == null)
            Memory.Clear();   // кнопка MC сверху — очищает всю память
        else
            Memory.Remove(item); // MC в строке списка — удаляет одну ячейку
    }

    // ========================================================
    //  Вспомогательное
    // ========================================================
    // Число → строка для дисплея (точка как разделитель, 15 значащих цифр: 0.1+0.2 даёт 0.3).
    private static string ToText(double value)
    {
        if (value == 0) return DisplayConstants.Zero; // заодно убирает «-0»
        return value.ToString("G15", CultureInfo.InvariantCulture);
    }
}
