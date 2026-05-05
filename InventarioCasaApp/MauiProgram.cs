using ZXing.Net.Maui;
using Plugin.LocalNotification;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseBarcodeReader();

        builder.Services.AddLocalNotification();

        return builder.Build();
    }
}