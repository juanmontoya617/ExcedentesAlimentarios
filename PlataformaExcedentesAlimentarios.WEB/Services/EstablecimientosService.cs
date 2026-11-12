
using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class EstablecimientosService
{
    private readonly HttpClient _http;
    private readonly IAccountsService _accountsService;

    public EstablecimientosService(
        HttpClient http,
        IAccountsService accountsService)
    {
        _http = http;
        _accountsService = accountsService;
    }

    public async Task<List<Establecimiento>> ObtenerTodosAsync()
    {
        await _accountsService.PrepararAutorizacionAsync();

        return await _http.GetFromJsonAsync<List<Establecimiento>>(
            "api/Establecimientos") ?? new();
    }

    public async Task<Establecimiento?> ObtenerPorIdAsync(int id)
    {
        await _accountsService.PrepararAutorizacionAsync();

        return await _http.GetFromJsonAsync<Establecimiento>(
            $"api/Establecimientos/{id}");
    }

    public async Task CrearAsync(Establecimiento establecimiento)
    {
        await _accountsService.PrepararAutorizacionAsync();

        var respuesta = await _http.PostAsJsonAsync(
            "api/Establecimientos", establecimiento);

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task ActualizarAsync(
        int id,
        Establecimiento establecimiento)
    {
        await _accountsService.PrepararAutorizacionAsync();

        var respuesta = await _http.PutAsJsonAsync(
            $"api/Establecimientos/{id}", establecimiento);

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task EliminarAsync(int id)
    {
        await _accountsService.PrepararAutorizacionAsync();

        var respuesta = await _http.DeleteAsync(
            $"api/Establecimientos/{id}");

        respuesta.EnsureSuccessStatusCode();
    }
}
