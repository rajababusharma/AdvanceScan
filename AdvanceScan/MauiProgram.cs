using AdvanceScan.Services;
using AdvanceScan.ViewModels;
using Microsoft.Extensions.Logging;

namespace AdvanceScan
{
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddSingleton<DatabaseService>();
                builder.Services.AddTransient<ScanningViewModel>();
            builder.Services.AddSingleton<ExportService>();

            return builder.Build();
        }
    }
}
