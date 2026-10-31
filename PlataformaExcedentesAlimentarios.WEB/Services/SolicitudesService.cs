using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class SolicitudesService
{
    private readonly HttpClient _http;

    public SolicitudesService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<SolicitudDto>> ObtenerTodosAsync()
    {
        return await ObtenerTodasAsync();
    }

    public async Task<List<SolicitudDto>> ObtenerTodasAsync()
    {
        try
        {
            var entidades = await _http.GetFromJsonAsync<List<Solicitud>>("api/Solicitudes");
            if (entidades != null && entidades.Count > 0)
            {
                return entidades.Select(s => new SolicitudDto
                {
                    IdSolicitud = s.IdSolicitud,
                    CodigoSolicitud = s.CodigoSolicitud,
                    FechaSolicitud = s.FechaSolicitud,
                    Justificacion = s.Justificacion,
                    EstadoSolicitud = s.EstadoSolicitud.ToString(),
                    Estado = s.EstadoSolicitud.ToString(),
                    UserId = s.UserId
                }).ToList();
            }
        }
        catch
        {
        }

        return new List<SolicitudDto>();
    }

    public async Task<SolicitudDto?> ObtenerPorIdAsync(int id)
    {
        try
        {
            var s = await _http.GetFromJsonAsync<Solicitud>($"api/Solicitudes/{id}");
            if (s == null) return null;

            return new SolicitudDto
            {
                IdSolicitud = s.IdSolicitud,
                CodigoSolicitud = s.CodigoSolicitud,
                FechaSolicitud = s.FechaSolicitud,
                Justificacion = s.Justificacion,
                EstadoSolicitud = s.EstadoSolicitud.ToString(),
                Estado = s.EstadoSolicitud.ToString(),
                UserId = s.UserId
            };
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> CrearAsync(Solicitud solicitud)
    {
        var response = await _http.PostAsJsonAsync("api/Solicitudes", solicitud);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ActualizarAsync(int id, Solicitud solicitud)
    {
        var response = await _http.PutAsJsonAsync($"api/Solicitudes/{id}", solicitud);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ActualizarEstadoAsync(int id, EstadoSolicitud nuevoEstado)
    {
        return await ActualizarEstadoAsync(id, nuevoEstado.ToString());
    }

    public async Task<bool> ActualizarEstadoAsync(int id, string nuevoEstado)
    {
        var response = await _http.PutAsJsonAsync($"api/Solicitudes/{id}/estado", new { Estado = nuevoEstado });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/Solicitudes/{id}");
        return response.IsSuccessStatusCode;
    }

    public class SolicitudDto
    {
        public int IdSolicitud { get; set; }
        public string CodigoSolicitud { get; set; } = string.Empty;
        public DateTime FechaSolicitud { get; set; }
        public string Justificacion { get; set; } = string.Empty;
        public string EstadoSolicitud { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public List<DetalleSolicitudDto> Detalles { get; set; } = new();
    }

    public class DetalleSolicitudDto
    {
        public int IdDetalleSolicitud { get; set; }
        public int IdSolicitud { get; set; }
        public int IdExcedente { get; set; }
        public string Excedente { get; set; } = string.Empty;
        public string NombreExcedente { get; set; } = string.Empty;
        public decimal CantidadSolicitada { get; set; }
    }
}