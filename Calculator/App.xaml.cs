namespace Calculator;

public partial class App : Application
{
    private readonly MainPage _mainPage;

    // MainPage приходит из контейнера зависимостей (см. MauiProgram.cs)
    public App(MainPage mainPage)
    {
        InitializeComponent();
        _mainPage = mainPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_mainPage)
        {
            Title = "Калькулятор",
            Width = 780,
            Height = 660
        };
    }
}
