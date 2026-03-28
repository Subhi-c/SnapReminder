using Microsoft.Extensions.Logging;

namespace SnapReminder;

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
#if WINDOWS
		builder.Services.AddSingleton<IScreenshotService, ScreenshotService>();
#else
		builder.Services.AddSingleton<IScreenshotService, NoOpScreenshotService>();
#endif
#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
