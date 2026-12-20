using CalculatorCore;
using Microsoft.Extensions.Logging;

namespace Calculator;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Внедрение зависимостей: страница получает ViewModel через конструктор
        builder.Services.AddTransient<ICalculatorViewModel, CalculatorViewModel>();
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        // Ошибки привязок появятся в окне Output → Debug
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
