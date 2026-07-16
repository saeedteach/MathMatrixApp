using Microsoft.Extensions.Logging;
using MathMatrixApp.Services;
using CommunityToolkit.Maui;
using SkiaSharp.Views.Maui.Controls;
using SkiaSharp.Views.Maui.Handlers;

namespace MathMatrixApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureMauiHandlers(handlers =>
            {
                // ★★★ ثبت هندلر SkiaSharp برای SKCanvasView ★★★
                handlers.AddHandler<SkiaSharp.Views.Maui.Controls.SKCanvasView,
                                    SkiaSharp.Views.Maui.Handlers.SKCanvasViewHandler>();
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ==================== ثبت سرویس‌ها ====================
        builder.Services.AddSingleton<MatrixService>();
        builder.Services.AddSingleton<PermutationService>();

        // سرویس‌های آینده (وقتی آماده شدند uncomment کنید)
        // builder.Services.AddSingleton<LatexService>();
        // builder.Services.AddSingleton<DatabaseService>();

#if DEBUG
        // builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}