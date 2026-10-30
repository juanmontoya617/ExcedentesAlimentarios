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
        return await _http.GetFromJsonAsync<List<SolicitudDto>>(
            "api/Solicitudes") ?? new();
    }

    public async Task<SolicitudDto?> ObtenerPorIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<SolicitudDto>(
            $"api/Solicitudes/{id}");
    }

    public async Task CrearAsync(Solicitud solicitud)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/Solicitudes",
            new
            {
                solicitud.Justificacion,
                solicitud.UserId,
                DetallesSolicitud = solicitud.DetallesSolicitud?.Select(d => new
                {
                    d.IdExcedente,
                    d.CantidadSolicitada
                }).ToList()
            });

        await AsegurarRespuestaExitosaAsync(respuesta);
    }

    public async Task ActualizarEstadoAsync(
        int id,
        EstadoSolicitud estado)
    {
        var solicitudActual = await ObtenerPorIdAsync(id);

        if (solicitudActual is null)
        {
            throw new InvalidOperationException(
                $"No se encontró la solicitud con identificador {id}.");
        }

        var respuesta = await _http.PutAsJsonAsync(
            $"api/Solicitudes/{id}",
            new
            {
                solicitudActual.IdSolicitud,
                solicitudActual.CodigoSolicitud,
                solicitudActual.FechaSolicitud,
                solicitudActual.Justificacion,
                EstadoSolicitud = estado,
                solicitudActual.UserId
            });

        await AsegurarRespuestaExitosaAsync(respuesta);
    }

    public async Task EliminarAsync(int id)
    {
        var respuesta = await _http.DeleteAsync(
            $"api/Solicitudes/{id}");

        await AsegurarRespuestaExitosaAsync(respuesta);
    }

    private static async Task AsegurarRespuestaExitosaAsync(
        HttpResponseMessage respuesta)
    {
        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"La API respondió {(int)respuesta.StatusCode} " +
                $"({respuesta.ReasonPhrase}). Detalle: {detalle}");
        }
    }

    public class SolicitudDto
    {
        public int IdSolicitud { get; set; }

        public string CodigoSolicitud { get; set; } = string.Empty;

        public DateTime FechaSolicitud { get; set; }

        public string Justificacion { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public List<DetalleSolicitudDto> Detalles { get; set; } = new();
    }

    public class DetalleSolicitudDto
    {
        public int IdDetalleSolicitud { get; set; }

        public int IdExcedente { get; set; }

        public string Excedente { get; set; } = string.Empty;

        public decimal CantidadSolicitada { get; set; }
    }

}