
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using PlataformaExcedentesAlimentarios.Shared.Enums;
using System.Security.Claims;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/[controller]")]
public class RegistrosEntregaController : ControllerBase
{
    private readonly DataContext _context;

    public RegistrosEntregaController(DataContext context)
    {
        _context = context;
    }

    // ADMIN, DONANTE Y BENEFICIARIO:
    // El beneficiario únicamente consulta sus propios registros.
    [HttpGet]
    [Authorize(Roles = "Admin,Donante,Beneficiario")]
    public async Task<ActionResult<IEnumerable<RegistroEntrega>>> Get()
    {
        var consulta = _context.RegistrosEntrega.AsNoTracking();

        if (User.IsInRole("Beneficiario"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Forbid();
            }

            consulta = consulta.Where(r =>
                r.Solicitud != null &&
                r.Solicitud.UserId == userId);
        }

        return Ok(await consulta.ToListAsync());
    }

    // ADMIN, DONANTE Y BENEFICIARIO:
    // También se valida la propiedad cuando consultan un registro por ID.
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Donante,Beneficiario")]
    public async Task<ActionResult<RegistroEntrega>> Get(int id)
    {
        var consulta = _context.RegistrosEntrega.AsNoTracking();

        if (User.IsInRole("Beneficiario"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Forbid();
            }

            consulta = consulta.Where(r =>
                r.Solicitud != null &&
                r.Solicitud.UserId == userId);
        }

        var registro = await consulta.FirstOrDefaultAsync(
            r => r.IdRegistroEntrega == id);

        if (registro == null)
        {
            return NotFound($"No se encontró el registro con ID {id}.");
        }

        return Ok(registro);
    }

    // ADMIN Y DONANTE: pueden crear registros.


    [HttpPost]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<ActionResult<RegistroEntrega>> Post(
        [FromBody] RegistroEntrega registro)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (registro.IdSolicitud <= 0)
        {
            return BadRequest("Debes indicar una solicitud válida.");
        }

        var strategy = _context.Database.CreateExecutionStrategy();

        ActionResult<RegistroEntrega>? resultado = null;

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Cambiamos el estado únicamente si todavía está aprobada.
                // Esto evita procesar dos entregas para la misma solicitud.
                var solicitudActualizada = await _context.Solicitudes
                    .Where(s =>
                        s.IdSolicitud == registro.IdSolicitud &&
                        s.EstadoSolicitud == EstadoSolicitud.Aprobada)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(
                            s => s.EstadoSolicitud,
                            EstadoSolicitud.Entregada));

                if (solicitudActualizada == 0)
                {
                    await transaction.RollbackAsync();

                    var solicitudExiste = await _context.Solicitudes
                        .AsNoTracking()
                        .AnyAsync(s => s.IdSolicitud == registro.IdSolicitud);

                    if (!solicitudExiste)
                    {
                        resultado = NotFound(
                            "No se encontró la solicitud indicada.");
                    }
                    else
                    {
                        resultado = Conflict(
                            "La solicitud no está aprobada o ya tiene una entrega registrada.");
                    }

                    return;
                }

                var entregaExiste = await _context.RegistrosEntrega
                    .AnyAsync(r => r.IdSolicitud == registro.IdSolicitud);

                if (entregaExiste)
                {
                    await transaction.RollbackAsync();

                    resultado = Conflict(
                        "Esta solicitud ya tiene un registro de entrega.");

                    return;
                }

                var detalles = await _context.DetallesSolicitud
                    .Where(d => d.IdSolicitud == registro.IdSolicitud)
                    .ToListAsync();

                if (!detalles.Any())
                {
                    await transaction.RollbackAsync();

                    resultado = Conflict(
                        "La solicitud no tiene detalles de inventario.");

                    return;
                }

                foreach (var detalle in detalles)
                {
                    var filasActualizadas =
                        await _context.ExcedentesAlimentarios
                            .Where(e =>
                                e.IdExcedente == detalle.IdExcedente &&
                                e.CantidadReservada >= detalle.CantidadSolicitada)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(
                                    e => e.CantidadReservada,
                                    e => e.CantidadReservada -
                                         detalle.CantidadSolicitada)
                                .SetProperty(
                                    e => e.CantidadEntregada,
                                    e => e.CantidadEntregada +
                                         detalle.CantidadSolicitada));

                    if (filasActualizadas == 0)
                    {
                        await transaction.RollbackAsync();

                        resultado = Conflict(
                            "No fue posible actualizar el inventario. " +
                            "Verifica las cantidades reservadas.");

                        return;
                    }
                }

                if (registro.FechaEntrega == default)
                {
                    registro.FechaEntrega = DateTime.UtcNow;
                }

                registro.Solicitud = null;

                _context.RegistrosEntrega.Add(registro);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                resultado = CreatedAtAction(
                    nameof(Get),
                    new { id = registro.IdRegistroEntrega },
                    registro);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        });

        return resultado!;
    }


    // ADMIN Y DONANTE: pueden actualizar registros.

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<IActionResult> Put(
        int id,
        [FromBody] RegistroEntrega registro)
    {
        if (id != registro.IdRegistroEntrega)
        {
            return BadRequest(
                "El ID de la URL no coincide con el ID del modelo.");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var registroExistente = await _context.RegistrosEntrega
            .FirstOrDefaultAsync(r => r.IdRegistroEntrega == id);

        if (registroExistente == null)
        {
            return NotFound(
                $"El registro con ID {id} no existe.");
        }

        // Solo permitimos actualizar los datos del receptor.
        registroExistente.ReceptorNombre = registro.ReceptorNombre;
        registroExistente.ReceptorDocumento = registro.ReceptorDocumento;
        registroExistente.CodigoVerificacion = registro.CodigoVerificacion;
        registroExistente.Observaciones = registro.Observaciones;

        await _context.SaveChangesAsync();

        return NoContent();
    }


    // ÚNICAMENTE ADMIN: puede eliminar registros.

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var registro = await _context.RegistrosEntrega
            .FirstOrDefaultAsync(r => r.IdRegistroEntrega == id);

        if (registro == null)
        {
            return NotFound(
                $"No se encontró el registro con ID {id}.");
        }

        return Conflict(
            "No está permitido eliminar registros de entrega. " +
            "El historial debe conservarse para garantizar la trazabilidad.");
    }

}

