
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExcedentesAlimentariosController : ControllerBase
    {
        private readonly DataContext _context;

        public ExcedentesAlimentariosController(DataContext context)
        {
            _context = context;
        }

        // GET: api/ExcedentesAlimentarios
        [HttpGet]
        public async Task<IActionResult> GetExcedentes(
            [FromQuery] bool soloDisponibles = false)
        {
            var fechaColombia = ObtenerFechaColombia();
            var consulta = _context.ExcedentesAlimentarios
                .AsNoTracking()
                .AsQueryable();

            if (soloDisponibles)
            {
                consulta = consulta.Where(e =>
                    e.FechaLimiteConsumo >= fechaColombia &&
                    e.CantidadPublicada >
                    e.CantidadReservada + e.CantidadEntregada);
            }

            var excedentes = await consulta.ToListAsync();

            return Ok(excedentes.Select(e =>
                CrearRespuesta(e, fechaColombia)));
        }

        // GET: api/ExcedentesAlimentarios/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExcedente(int id)
        {
            var excedente = await _context.ExcedentesAlimentarios
                .AsNoTracking()
                .Where(e => e.IdExcedente == id)
                .FirstOrDefaultAsync();

            if (excedente == null)
            {
                return NotFound("No se encontró el excedente.");
            }

            return Ok(CrearRespuesta(excedente, ObtenerFechaColombia()));
        }

        private static object CrearRespuesta(
            ExcedenteAlimentario excedente,
            DateTime fechaColombia)
        {
            var diasRestantes =
                (excedente.FechaLimiteConsumo.Date - fechaColombia).Days;
            var estaVencido = diasRestantes < 0;

            return new
            {
                excedente.IdExcedente,
                excedente.Titulo,
                excedente.Descripcion,
                excedente.CantidadPublicada,
                excedente.CantidadReservada,
                excedente.CantidadEntregada,
                excedente.CantidadDisponible,
                excedente.UnidadMedida,
                excedente.FechaPublicacion,
                excedente.FechaLimiteConsumo,
                Estado = estaVencido
                    ? "Vencido"
                    : excedente.EstadoExcedente.ToString(),
                DiasRestantes = diasRestantes,
                EsVencido = estaVencido,
                PuedeSolicitar = !estaVencido &&
                    diasRestantes > 3 &&
                    excedente.CantidadDisponible > 0,
                excedente.IdEstablecimiento,
                excedente.IdCategoriaAlimento
            };
        }

        private static DateTime ObtenerFechaColombia()
        {
            var zonaColombia = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows()
                    ? "SA Pacific Standard Time"
                    : "America/Bogota");

            return TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                zonaColombia).Date;
        }

        // POST: api/ExcedentesAlimentarios

        [HttpPost]
        public async Task<IActionResult> PostExcedente(
            ExcedenteAlimentario excedente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validamos que la cantidad inicial sea positiva.
            if (excedente.CantidadPublicada <= 0)
            {
                return BadRequest(
                    "La cantidad publicada debe ser mayor que cero.");
            }

            var establecimientoExiste = await _context.Establecimientos
                .AnyAsync(e =>
                    e.IdEstablecimiento == excedente.IdEstablecimiento);

            if (!establecimientoExiste)
            {
                return BadRequest(
                    "El establecimiento indicado no existe.");
            }

            var categoriaExiste = await _context.CategoriasAlimento
                .AnyAsync(c =>
                    c.IdCategoriaAlimento == excedente.IdCategoriaAlimento);

            if (!categoriaExiste)
            {
                return BadRequest(
                    "La categoría de alimento indicada no existe.");
            }

            // El inventario comienza sin reservas ni entregas.
            excedente.CantidadReservada = 0;
            excedente.CantidadEntregada = 0;

            // La fecha de publicación se establece desde el servidor.
            excedente.FechaPublicacion = DateTime.UtcNow;

            _context.ExcedentesAlimentarios.Add(excedente);

            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                mensaje = "Excedente alimentario creado correctamente.",
                excedente.IdExcedente,
                excedente.IdEstablecimiento,
                excedente.IdCategoriaAlimento
            });
        }


        // PUT: api/ExcedentesAlimentarios/5

        [HttpPut("{id}")]
        public async Task<IActionResult> PutExcedente(
            int id,
            ExcedenteAlimentario excedente)
        {
            if (id != excedente.IdExcedente)
            {
                return BadRequest(
                    "El ID de la URL no coincide con el del excedente.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existente = await _context.ExcedentesAlimentarios
                .FirstOrDefaultAsync(e => e.IdExcedente == id);

            if (existente == null)
            {
                return NotFound("No se encontró el excedente.");
            }

            var establecimientoExiste = await _context.Establecimientos
                .AnyAsync(e =>
                    e.IdEstablecimiento == excedente.IdEstablecimiento);

            if (!establecimientoExiste)
            {
                return BadRequest(
                    "El establecimiento indicado no existe.");
            }

            var categoriaExiste = await _context.CategoriasAlimento
                .AnyAsync(c =>
                    c.IdCategoriaAlimento == excedente.IdCategoriaAlimento);

            if (!categoriaExiste)
            {
                return BadRequest(
                    "La categoría de alimento indicada no existe.");
            }

            // La cantidad publicada no puede ser inferior
            // a las cantidades reservadas y entregadas.
            var cantidadComprometida =
                existente.CantidadReservada +
                existente.CantidadEntregada;

            if (excedente.CantidadPublicada < cantidadComprometida)
            {
                return Conflict(
                    "La cantidad publicada no puede ser inferior " +
                    "a las cantidades reservadas y entregadas.");
            }

            // Actualizamos únicamente los datos editables.
            existente.Titulo = excedente.Titulo;
            existente.Descripcion = excedente.Descripcion;
            existente.CantidadPublicada = excedente.CantidadPublicada;
            existente.FechaLimiteConsumo = excedente.FechaLimiteConsumo;
            existente.IdEstablecimiento = excedente.IdEstablecimiento;
            existente.IdCategoriaAlimento = excedente.IdCategoriaAlimento;

            // La unidad no se modifica si ya existen solicitudes.
            var tieneSolicitudes = await _context.DetallesSolicitud
                .AnyAsync(d => d.IdExcedente == id);

            if (!tieneSolicitudes)
            {
                existente.UnidadMedida = excedente.UnidadMedida;
            }

            // Se conservan CantidadReservada, CantidadEntregada,
            // FechaPublicacion y EstadoExcedente.

            await _context.SaveChangesAsync();

            return NoContent();
        }


        // DELETE: api/ExcedentesAlimentarios/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteExcedente(int id)
        {
            var excedente = await _context.ExcedentesAlimentarios
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdExcedente == id);

            if (excedente == null)
            {
                return NotFound("No se encontró el excedente.");
            }

            return Conflict(
                "No está permitida la eliminación de excedentes. " +
                "Los registros deben conservarse para garantizar " +
                "la trazabilidad del inventario y las solicitudes.");
        }
    }
}
