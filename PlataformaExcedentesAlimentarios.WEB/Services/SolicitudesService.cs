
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
        await _accountsService.PrepararAutorizacionAsync();

        // Evitar referencias circulares al serializar.
        solicitud.User = null;

        if (solicitud.DetallesSolicitud != null)
        {
            foreach (var detalle in solicitud.DetallesSolicitud)
            {
                detalle.Solicitud = null;
                detalle.ExcedenteAlimentario = null;
            }
        }

        var response = await _http.PostAsJsonAsync(
            "api/Solicitudes",
            solicitud);

        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(detalle)
                    ? $"No fue posible crear la solicitud. Código: {(int)response.StatusCode}."
                    : detalle);
        }

        return true;
    }

    public async Task<bool> ActualizarAsync(int id, Solicitud solicitud)
    {
        var response = await _http.PutAsJsonAsync($"api/Solicitudes/{id}", solicitud);
        return response.IsSuccessStatusCode;
    }

    // Actualizar el estado de una solicitud

    public async Task<bool> ActualizarEstadoAsync(
        int id,
        EstadoSolicitud nuevoEstado)
    {
        if (!Enum.IsDefined(typeof(EstadoSolicitud), nuevoEstado))
        {
            throw new ArgumentException("El estado indicado no es válido.");
        }

        await _accountsService.PrepararAutorizacionAsync();

        var response = await _http.PutAsJsonAsync(
            $"api/Solicitudes/{id}/estado",
            new
            {
                Estado = nuevoEstado.ToString()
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
        // La eliminación física de solicitudes está deshabilitada.
        // Se conserva el historial para garantizar la trazabilidad.
        throw new InvalidOperationException(
            "No está permitida la eliminación de solicitudes. " +
            "Si una solicitud no debe continuar, debes cambiar su estado.");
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
