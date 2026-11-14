using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/[controller]")]
public class SolicitudesController : ControllerBase
{
    private readonly DataContext _context;

    public SolicitudesController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Solicitud>>> Get()
    {
        return Ok(await _context.Solicitudes.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<Solicitud>> Get(int id)
    {
        var solicitud = await _context.Solicitudes
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IdSolicitud == id);

        if (solicitud == null)
        {
            return NotFound($"No se encontró la solicitud con ID {id}.");
        }

        return Ok(solicitud);
    }



    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<Solicitud>> Post([FromBody] Solicitud solicitud)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (solicitud.DetallesSolicitud == null ||
            !solicitud.DetallesSolicitud.Any())
        {
            return BadRequest(
                "La solicitud debe contener al menos un excedente.");
        }

        if (solicitud.DetallesSolicitud.Any(d => d.CantidadSolicitada <= 0))
        {
            return BadRequest(
                "Todas las cantidades solicitadas deben ser mayores que cero.");
        }

        if (solicitud.DetallesSolicitud
            .GroupBy(d => d.IdExcedente)
            .Any(g => g.Count() > 1))
        {
            return BadRequest(
                "No puedes agregar el mismo excedente más de una vez.");
        }

        var strategy = _context.Database.CreateExecutionStrategy();

        ActionResult<Solicitud>? resultado = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var fechaColombia = ObtenerFechaColombia();
                var fechaMinimaPermitida = fechaColombia.AddDays(4);

                foreach (var detalle in solicitud.DetallesSolicitud)
                {
                    var excedenteExiste = await _context.ExcedentesAlimentarios
                        .AnyAsync(e => e.IdExcedente == detalle.IdExcedente);

                    if (!excedenteExiste)
                    {
                        await transaction.RollbackAsync();

                        resultado = BadRequest(
                            $"El excedente con ID {detalle.IdExcedente} no existe.");

                        return;
                    }

                    var filasActualizadas =
                        await _context.ExcedentesAlimentarios
                            .Where(e =>
                                e.IdExcedente == detalle.IdExcedente &&
                                e.FechaLimiteConsumo >= fechaMinimaPermitida &&
                                e.CantidadPublicada -
                                e.CantidadReservada -
                                e.CantidadEntregada >= detalle.CantidadSolicitada)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(
                                    e => e.CantidadReservada,
                                    e => e.CantidadReservada +
                                         detalle.CantidadSolicitada));

                    if (filasActualizadas == 0)
                    {
                        await transaction.RollbackAsync();

                        var fechaLimite = await _context
                            .ExcedentesAlimentarios
                            .Where(e => e.IdExcedente == detalle.IdExcedente)
                            .Select(e => (DateTime?)e.FechaLimiteConsumo)
                            .FirstOrDefaultAsync();

                        resultado = fechaLimite.HasValue &&
                            fechaLimite.Value.Date < fechaMinimaPermitida
                            ? Conflict(
                                $"El excedente ID {detalle.IdExcedente} " +
                                "no permite nuevas solicitudes porque vence " +
                                "en 3 días o menos.")
                            : Conflict(
                                $"No hay suficiente inventario disponible " +
                                $"para el excedente ID {detalle.IdExcedente}.");

                        return;
                    }

                    // Evitamos insertar entidades relacionadas enviadas desde el cliente.
                    detalle.ExcedenteAlimentario = null;
                    detalle.Solicitud = null;
                }

                solicitud.User = null;
                solicitud.EstadoSolicitud = EstadoSolicitud.Pendiente;

                _context.Solicitudes.Add(solicitud);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                // Devolvemos únicamente datos simples para evitar ciclos JSON.
                resultado = CreatedAtAction(
                    nameof(Get),
                    new { id = solicitud.IdSolicitud },
                    new
                    {
                        solicitud.IdSolicitud,
                        solicitud.CodigoSolicitud,
                        solicitud.FechaSolicitud,
                        solicitud.Justificacion,
                        EstadoSolicitud = solicitud.EstadoSolicitud.ToString(),
                        solicitud.UserId
                    });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });

        return resultado!;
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






    [HttpPut("{id:int}/estado")]
    [AllowAnonymous]
    public async Task<IActionResult> ActualizarEstado(
        int id,
        [FromBody] EstadoDto dto)
    {
        if (dto == null ||
            !Enum.TryParse<EstadoSolicitud>(
                dto.Estado,
                true,
                out var nuevoEstado) ||
            !Enum.IsDefined(typeof(EstadoSolicitud), nuevoEstado))
        {
            return BadRequest("El estado indicado no es válido.");
        }

        if (nuevoEstado != EstadoSolicitud.Aprobada &&
            nuevoEstado != EstadoSolicitud.Rechazada &&
            nuevoEstado != EstadoSolicitud.Cancelada)
        {
            return BadRequest("La transición de estado no está permitida.");
        }

        var strategy = _context.Database.CreateExecutionStrategy();

        IActionResult? resultado = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var filasActualizadas = await _context.Solicitudes
                    .Where(s =>
                        s.IdSolicitud == id &&
                        s.EstadoSolicitud == EstadoSolicitud.Pendiente)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(
                            s => s.EstadoSolicitud,
                            nuevoEstado));

                if (filasActualizadas == 0)
                {
                    await transaction.RollbackAsync();

                    var solicitudExiste = await _context.Solicitudes
                        .AsNoTracking()
                        .AnyAsync(s => s.IdSolicitud == id);

                    if (!solicitudExiste)
                    {
                        resultado = NotFound(
                            $"No se encontró la solicitud con ID {id}.");
                    }
                    else
                    {
                        resultado = Conflict(
                            "La solicitud ya fue modificada o no está pendiente.");
                    }

                    return;
                }

                if (nuevoEstado == EstadoSolicitud.Rechazada ||
                    nuevoEstado == EstadoSolicitud.Cancelada)
                {
                    var detalles = await _context.DetallesSolicitud
                        .Where(d => d.IdSolicitud == id)
                        .ToListAsync();

                    foreach (var detalle in detalles)
                    {
                        var filasInventario =
                            await _context.ExcedentesAlimentarios
                                .Where(e =>
                                    e.IdExcedente == detalle.IdExcedente &&
                                    e.CantidadReservada >= detalle.CantidadSolicitada)
                                .ExecuteUpdateAsync(setters => setters
                                    .SetProperty(
                                        e => e.CantidadReservada,
                                        e => e.CantidadReservada -
                                             detalle.CantidadSolicitada));

                        if (filasInventario == 0)
                        {
                            await transaction.RollbackAsync();

                            resultado = Conflict(
                                "No fue posible devolver una cantidad reservada. " +
                                "El inventario requiere revisión.");

                            return;
                        }
                    }
                }

                await transaction.CommitAsync();

                resultado = NoContent();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });

        return resultado!;
    }




    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Delete(int id)
    {
        var solicitudExiste = await _context.Solicitudes
            .AsNoTracking()
            .AnyAsync(s => s.IdSolicitud == id);

        if (!solicitudExiste)
        {
            return NotFound(
                $"No se encontró la solicitud con ID {id}.");
        }

        return Conflict(
            "No está permitida la eliminación de solicitudes. " +
            "El historial debe conservarse para garantizar " +
            "la trazabilidad de las solicitudes y entregas. " +
            "Si la solicitud no debe continuar, utiliza el cambio de estado.");
    }

}

public class EstadoDto
{
    public string Estado { get; set; } = string.Empty;
}
