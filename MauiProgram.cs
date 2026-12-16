using ManoleAndreeaMadalinaLab7.Data;
using Microsoft.Extensions.Logging;


namespace ManoleAndreeaMadalinaLab7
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

            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri(Constants.BaseAddress),
                Timeout = TimeSpan.FromSeconds(2)
            });
            builder.Services.AddSingleton<IShopListService, RestShopListService>();
            builder.Services.AddSingleton<ListEntryPage>();
            builder.Services.AddTransient<ListPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
