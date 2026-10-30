using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class RegistrosEntregaService
{
    private readonly HttpClient _http;

    public RegistrosEntregaService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<RegistroEntregaDto>> ObtenerTodosAsync()
    {
        return await _http.GetFromJsonAsync<List<RegistroEntregaDto>>(
            "api/RegistrosEntrega") ?? new();
    }

    public async Task<RegistroEntregaDto?> ObtenerPorIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<RegistroEntregaDto>(
            $"api/RegistrosEntrega/{id}");
    }

    public async Task CrearAsync(RegistroEntrega registro)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/RegistrosEntrega",
            new
            {
                registro.ReceptorNombre,
                registro.ReceptorDocumento,
                registro.CodigoVerificacion,
                registro.Observaciones,
                registro.IdSolicitud
            });

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task ActualizarAsync(int id, RegistroEntrega registro)
    {
        var respuesta = await _http.PutAsJsonAsync(
            $"api/RegistrosEntrega/{id}",
            new
            {
                IdRegistroEntrega = id,
                registro.ReceptorNombre,
                registro.ReceptorDocumento,
                registro.Observaciones
            });

        respuesta.EnsureSuccessStatusCode();
    }

    public class RegistroEntregaDto
    {
        public int IdRegistroEntrega { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string ReceptorNombre { get; set; } = string.Empty;
        public string ReceptorDocumento { get; set; } = string.Empty;
        public string? CodigoVerificacion { get; set; }
        public string? Observaciones { get; set; }
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
        public string EstadoSolicitud { get; set; } = string.Empty;
    }
}