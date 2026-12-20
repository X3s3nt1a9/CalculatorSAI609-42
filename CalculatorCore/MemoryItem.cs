using CommunityToolkit.Mvvm.ComponentModel;

namespace CalculatorCore;

/// <summary>
/// Одна ячейка памяти. Наследуем ObservableObject, чтобы при M+ / M−
/// число в списке обновлялось на экране само.
/// </summary>
public partial class MemoryItem : ObservableObject
{
    [ObservableProperty]
    private double _value;

    public MemoryItem(double value)
    {
        _value = value;
    }
}
