using System.Net.Http.Json;

namespace PlataformaExcedentesAlimentarios.WEB.Services;

public class ExcedentesService
{
    private readonly HttpClient _http;

    public ExcedentesService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ExcedenteDto>> ObtenerTodosAsync()
    {
        return await _http.GetFromJsonAsync<List<ExcedenteDto>>(
            "api/ExcedentesAlimentarios") ?? new();
    }

    public async Task<ExcedenteDto?> ObtenerPorIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<ExcedenteDto>(
            $"api/ExcedentesAlimentarios/{id}");
    }

    public async Task<List<EstablecimientoDto>> ObtenerEstablecimientosAsync()
    {
        return await _http.GetFromJsonAsync<List<EstablecimientoDto>>(
            "api/Establecimientos") ?? new();
    }

    public async Task<List<CategoriaDto>> ObtenerCategoriasAsync()
    {
        return await _http.GetFromJsonAsync<List<CategoriaDto>>(
            "api/Categorias") ?? new();
    }

    public async Task CrearAsync(ExcedenteDto excedente)
    {
        var respuesta = await _http.PostAsJsonAsync(
            "api/ExcedentesAlimentarios", new
            {
                excedente.Titulo,
                excedente.Descripcion,
                excedente.CantidadPublicada,
                excedente.CantidadReservada,
                excedente.CantidadEntregada,
                excedente.UnidadMedida,
                excedente.FechaPublicacion,
                excedente.FechaLimiteConsumo,
                EstadoExcedente = 0,
                excedente.IdEstablecimiento,
                excedente.IdCategoriaAlimento
            });

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task ActualizarAsync(int id, ExcedenteDto excedente)
    {
        var respuesta = await _http.PutAsJsonAsync(
            $"api/ExcedentesAlimentarios/{id}", new
            {
                IdExcedente = id,
                excedente.Titulo,
                excedente.Descripcion,
                excedente.CantidadPublicada,
                excedente.CantidadReservada,
                excedente.CantidadEntregada,
                excedente.UnidadMedida,
                excedente.FechaPublicacion,
                excedente.FechaLimiteConsumo,
                EstadoExcedente = 0,
                excedente.IdEstablecimiento,
                excedente.IdCategoriaAlimento
            });

        respuesta.EnsureSuccessStatusCode();
    }

    public async Task EliminarAsync(int id)
    {
        var respuesta = await _http.DeleteAsync(
            $"api/ExcedentesAlimentarios/{id}");

        respuesta.EnsureSuccessStatusCode();
    }

    public class ExcedenteDto
    {
        public int IdExcedente { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal CantidadPublicada { get; set; }
        public decimal CantidadReservada { get; set; }
        public decimal CantidadEntregada { get; set; }
        public decimal CantidadDisponible { get; set; }
        public string UnidadMedida { get; set; } = "kg";
        public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;
        public DateTime FechaLimiteConsumo { get; set; }
        public string Estado { get; set; } = "Disponible";
        public int IdEstablecimiento { get; set; }
        public int IdCategoriaAlimento { get; set; }
    }

    public class EstablecimientoDto
    {
        public int IdEstablecimiento { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class CategoriaDto
    {
        public int IdCategoriaAlimento { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
    }
}