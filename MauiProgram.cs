using CyberQuest.ViewModels;
using CyberQuest.Views;

namespace CyberQuest;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<ScenarioViewModel>();
        builder.Services.AddTransient<ScenarioPage>();
        builder.Services.AddTransient<ScenariosViewModel>();
        builder.Services.AddTransient<ScenariosPage>();
        builder.Services.AddTransient<ProgressViewModel>();
        builder.Services.AddTransient<ProgressPage>();

        return builder.Build();
    }
}
