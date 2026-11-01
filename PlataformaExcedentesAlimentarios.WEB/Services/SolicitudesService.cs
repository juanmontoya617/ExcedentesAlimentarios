
using System.Net.Http.Json;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class SolicitudesService
{
    private readonly HttpClient _http;
    private readonly AccountsService _accountsService;

    public SolicitudesService(
        HttpClient http,
        AccountsService accountsService)
    {
        _http = http;
        _accountsService = accountsService;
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

            if (s == null)
                return null;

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

    // Actualizar el estado de una solicitud
    public async Task<bool> ActualizarEstadoAsync(int id, EstadoSolicitud nuevoEstado)
    {
        var solicitudActual = await ObtenerPorIdAsync(id);

        if (solicitudActual is null)
        {
            throw new InvalidOperationException(
                $"No se encontró la solicitud con identificador {id}.");
        }

        // Recuperar el JWT antes de llamar al endpoint protegido.
        await _accountsService.PrepararAutorizacionAsync();

        var response = await _http.PutAsJsonAsync(
            $"api/Solicitudes/{id}",
            new
            {
                solicitudActual.IdSolicitud,
                solicitudActual.CodigoSolicitud,
                solicitudActual.FechaSolicitud,
                solicitudActual.Justificacion,
                EstadoSolicitud = nuevoEstado,
                solicitudActual.UserId
            });

        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Error {(int)response.StatusCode} ({response.ReasonPhrase}). Detalle: {detalle}");
        }

        return true;
    }

    public async Task<bool> ActualizarEstadoAsync(int id, string nuevoEstado)
    {
        if (!Enum.TryParse<EstadoSolicitud>(nuevoEstado, true, out var estado))
        {
            throw new ArgumentException(
                $"El estado '{nuevoEstado}' no es válido.");
        }

        return await ActualizarEstadoAsync(id, estado);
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
