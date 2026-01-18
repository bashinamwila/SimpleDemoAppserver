using Csla.Configuration;
using Marimer.Blazor.RenderMode;
using Person.Blazor.App.Client.Pages;
using Person.Blazor.App.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddHttpContextAccessor();

// Configure HttpClient to accept dev certificates
builder.Services.AddHttpClient();
builder.Services.ConfigureAll<HttpClientFactoryOptions>(options =>
{
    options.HttpMessageHandlerBuilderActions.Add(b =>
    {
        b.PrimaryHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
    });
});

builder.Services.AddControllers();

builder.Services.AddCsla(o => o
    .AddAspNetCore()
    .AddServerSideBlazor(ssb => ssb.UseInMemoryApplicationContextManager = false)
    .DataPortal(dp => dp.AddClientSideDataPortal(cp => cp
        .UseHttpProxy(hp => hp.DataPortalUrl = "https://localhost:5001/api/dataportal"))));

builder.Services.AddRenderModeDetection();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Person.Blazor.App.Client._Imports).Assembly);

app.Run();
