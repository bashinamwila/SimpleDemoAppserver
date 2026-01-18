using Csla.Configuration;
using Marimer.Blazor.RenderMode.WebAssembly;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddCsla(o => o
    .AddBlazorWebAssembly(bw => bw.SyncContextWithServer = true)
    .DataPortal(dp => dp.AddClientSideDataPortal(cp => cp
        .UseHttpProxy(hp => hp.DataPortalUrl = "https://localhost:5001/api/dataportal"))));

builder.Services.AddRenderModeDetection();

await builder.Build().RunAsync();
