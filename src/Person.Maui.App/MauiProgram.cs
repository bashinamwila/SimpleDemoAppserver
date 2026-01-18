using Csla.Configuration;
using Microsoft.Extensions.Logging;
using Person.Maui.App.ViewModels;
using Person.Maui.App.Views;

namespace Person.Maui.App;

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

        // For physical Android device, use the dev machine's actual IP address
        // For emulator, use 10.0.2.2 (emulator's way to reach host localhost)
        // Change this IP to match your dev machine's IP address
        var devMachineIp = "10.162.73.62";
#if ANDROID
        var dataPortalUrl = $"https://{devMachineIp}:5001/api/dataportal";
#else
        var dataPortalUrl = "https://localhost:5001/api/dataportal";
#endif

        // Configure HttpClient to accept dev certificates
        builder.Services.AddHttpClient("DataPortal", client => { })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            });

        builder.Services.AddCsla(o => o
            .DataPortal(dp => dp.AddClientSideDataPortal(cp => cp
                .UseHttpProxy(hp =>
                {
                    hp.DataPortalUrl = dataPortalUrl;
                    hp.HttpClientFactory = sp =>
                    {
                        var factory = sp.GetRequiredService<IHttpClientFactory>();
                        return factory.CreateClient("DataPortal");
                    };
                }))));

        builder.Services.AddTransient<PersonListViewModel>();
        builder.Services.AddTransient<PersonEditViewModel>();
        builder.Services.AddTransient<PersonListPage>();
        builder.Services.AddTransient<PersonEditPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
