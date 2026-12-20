using CommunityToolkit.Mvvm.ComponentModel;

namespace CalculatorCore;
public partial class MemoryItem : ObservableObject
{
    [ObservableProperty]
    private double _value;

    public MemoryItem(double value)
    {
        _value = value;
    }
}
