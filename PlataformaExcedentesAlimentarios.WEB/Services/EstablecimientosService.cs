using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class EstablecimientosService
{
    private readonly HttpClient _http;

    public EstablecimientosService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Establecimiento>> ObtenerTodosAsync()
    {
        return await _http.GetFromJsonAsync<List<Establecimiento>>(
            "api/Establecimientos") ?? new();
    }

    public async Task<Establecimiento?> ObtenerPorIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Establecimiento>(
            $"api/Establecimientos/{id}");
    }

    public async Task CrearAsync(Establecimiento establecimiento)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/Establecimientos", establecimiento);

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task ActualizarAsync(
        int id,
        Establecimiento establecimiento)
    {
        var respuesta = await _http.PutAsJsonAsync(
            $"api/Establecimientos/{id}", establecimiento);

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task EliminarAsync(int id)
    {
        var respuesta = await _http.DeleteAsync(
            $"api/Establecimientos/{id}");

        respuesta.EnsureSuccessStatusCode();
    }
}