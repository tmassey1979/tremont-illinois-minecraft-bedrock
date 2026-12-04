using Microsoft.Extensions.Logging;

namespace EarthBlocksApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();
        // System fonts only — no bundled .ttf required for CI/device builds

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
