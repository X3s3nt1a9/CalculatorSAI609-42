using CalculatorCore;

namespace Calculator;

public partial class MainPage : ContentPage
{
    public MainPage(ICalculatorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private void OnHistoryTabClicked(object? sender, EventArgs e)
    {
        HistoryPanel.IsVisible = true;
        MemoryPanel.IsVisible = false;

        HistoryIndicator.IsVisible = true;
        MemoryIndicator.IsVisible = false;

        HistoryTabButton.TextColor = Color.FromArgb("#FFFFFF");
        MemoryTabButton.TextColor = Color.FromArgb("#A0A0A0");
    }

    private void OnMemoryTabClicked(object? sender, EventArgs e)
    {
        HistoryPanel.IsVisible = false;
        MemoryPanel.IsVisible = true;

        HistoryIndicator.IsVisible = false;
        MemoryIndicator.IsVisible = true;

        HistoryTabButton.TextColor = Color.FromArgb("#A0A0A0");
        MemoryTabButton.TextColor = Color.FromArgb("#FFFFFF");
    }
}
