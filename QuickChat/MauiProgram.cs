using Microsoft.Extensions.Logging;

namespace QuickChat;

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

		builder.Services.AddSingleton<ViewModels.MainViewModel>();
		builder.Services.AddSingleton<MainPage>();

		builder.Services.AddTransient<ViewModels.SavedMessagesViewModel>();
		builder.Services.AddTransient<SavedMessagesPage>();

		return builder.Build();
	}
}
