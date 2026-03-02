using Microsoft.Extensions.Logging;
using NetNews.Services;
using NetNews.ViewModels;
using NetNews.Views;

namespace NetNews;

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
				fonts.AddFont("FontAwesome.otf", "FontAwesome");
			})
			.RegisterAppTypes();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}


	public static MauiAppBuilder RegisterAppTypes(this MauiAppBuilder builder)
	{
		builder.Services.AddHttpClient<INewsService, NewsService>(client =>
		{
			client.BaseAddress = new Uri("https://newsapi.org/v2");
			client.DefaultRequestHeaders.UserAgent.ParseAdd("maui-project");
		});
		builder.Services.AddTransient<HeadlinesViewModel>();
		builder.Services.AddTransient<HeadlinesView>();
		builder.Services.AddTransient<ArticleView>();
		builder.Services.AddTransient<AboutView>();
		builder.Services.AddTransient<ArticleDetailsView>();
		builder.Services.AddSingleton<INavigationService, NavigationService>();
		return builder;
	}
}
