using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PlataformaExcedentesAlimentarios.WEB;
using PlataformaExcedentesAlimentarios.WEB.Components;
using PlataformaExcedentesAlimentarios.WEB.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
new HttpClient
{
    BaseAddress = new Uri("https://localhost:7147/")
});

builder.Services.AddScoped<ExcedentesService>();
builder.Services.AddScoped<EstablecimientosService>();

builder.Services.AddScoped<AccountsService>();

builder.Services.AddScoped<IAccountsService>(
sp => sp.GetRequiredService<AccountsService>()
);

builder.Services.AddScoped<SolicitudesService>();
builder.Services.AddScoped<RegistrosEntregaService>();

await builder.Build().RunAsync();