using Microsoft.Extensions.Logging;
// using Microsoft.Maui.Controls.Handlers.Items2;

namespace Button.LayoutButton_Repro;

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
        builder.ConfigureMauiHandlers(opt =>
        {
            // opt.AddHandler<CollectionView, CollectionViewHandler2>();
        });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}