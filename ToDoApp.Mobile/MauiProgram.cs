
using Microsoft.Extensions.Logging;
using ToDoApp.Mobile.Services;

namespace ToDoApp.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        var apiUrl = DeviceInfo.Platform == DevicePlatform.Android
     ? "http://10.0.2.2:5013/api/"
     : "http://localhost:5013/api/";

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(apiUrl)
        });

        builder.Services.AddSingleton<TareaService>();
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
