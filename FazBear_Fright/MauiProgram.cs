using Microsoft.Extensions.Logging;

namespace FazBear_Fright;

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
				fonts.AddFont("Minecraft.ttf", "fnaf_font");
			});

		builder.Services.AddSingleton<Endo_M1MiC.FazBear_situation>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
