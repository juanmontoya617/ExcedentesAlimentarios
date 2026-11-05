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
        try
        {
            var entidades = await _http.GetFromJsonAsync<List<RegistroEntrega>>("api/RegistrosEntrega");
            if (entidades != null && entidades.Count > 0)
            {
                return entidades.Select(e => new RegistroEntregaDto
                {
                    IdRegistroEntrega = e.IdRegistroEntrega,
                    FechaEntrega = e.FechaEntrega,
                    ReceptorNombre = e.ReceptorNombre,
                    ReceptorDocumento = e.ReceptorDocumento,
                    CodigoVerificacion = e.CodigoVerificacion,
                    Observaciones = e.Observaciones,
                    IdSolicitud = e.IdSolicitud,
                    CodigoSolicitud = $"SOL-{e.IdSolicitud:D5}",
                    EstadoSolicitud = "Entregada"
                }).ToList();
            }
        }
        catch
        {
        }

        return new List<RegistroEntregaDto>();
    }

    public async Task<RegistroEntregaDto?> ObtenerPorIdAsync(int id)
    {
        try
        {
            var e = await _http.GetFromJsonAsync<RegistroEntrega>($"api/RegistrosEntrega/{id}");
            if (e == null) return null;

            return new RegistroEntregaDto
            {
                IdRegistroEntrega = e.IdRegistroEntrega,
                FechaEntrega = e.FechaEntrega,
                ReceptorNombre = e.ReceptorNombre,
                ReceptorDocumento = e.ReceptorDocumento,
                CodigoVerificacion = e.CodigoVerificacion,
                Observaciones = e.Observaciones,
                IdSolicitud = e.IdSolicitud,
                CodigoSolicitud = $"SOL-{e.IdSolicitud:D5}",
                EstadoSolicitud = "Entregada"
            };
        }
        catch
        {
            return null;
        }
    }

    public async Task CrearAsync(RegistroEntrega registro)
    {
        var respuesta = await _http.PostAsJsonAsync("api/RegistrosEntrega", new
        {
            FechaEntrega = registro.FechaEntrega == default ? DateTime.UtcNow : registro.FechaEntrega,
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
        var respuesta = await _http.PutAsJsonAsync($"api/RegistrosEntrega/{id}", new
        {
            IdRegistroEntrega = id,
            FechaEntrega = registro.FechaEntrega == default ? DateTime.UtcNow : registro.FechaEntrega,
            registro.ReceptorNombre,
            registro.ReceptorDocumento,
            registro.Observaciones
        });

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task EliminarAsync(int id)
    {
        var respuesta = await _http.DeleteAsync($"api/RegistrosEntrega/{id}");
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