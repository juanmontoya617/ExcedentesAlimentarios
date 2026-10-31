using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PlataformaExcedentesAlimentarios.WEB;
using PlataformaExcedentesAlimentarios.WEB.Components;
using PlataformaExcedentesAlimentarios.WEB.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Cliente HTTP apuntando a la WebAPI
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7147/")
});

// Registro de todos los servicios del equipo
builder.Services.AddScoped<AccountsService>();
builder.Services.AddScoped<IAccountsService, AccountsService>();
builder.Services.AddScoped<CategoriasService>();
builder.Services.AddScoped<EstablecimientosService>();
builder.Services.AddScoped<ExcedentesService>();
builder.Services.AddScoped<SolicitudesService>();
builder.Services.AddScoped<RegistrosEntregaService>();

await builder.Build().RunAsync();