using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SolicitudesController : ControllerBase
{
    private readonly DataContext _context;

    public SolicitudesController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Solicitudes
    // Consultar todas las solicitudes
    [HttpGet]
    public async Task<IActionResult> GetSolicitudes()
    {
        var solicitudes = await _context.Solicitudes
            .AsNoTracking()
            .Select(s => new
            {
                s.IdSolicitud,
                s.CodigoSolicitud,
                s.FechaSolicitud,
                s.Justificacion,
                Estado = s.EstadoSolicitud.ToString(),
                s.UserId,
                Detalles = s.DetallesSolicitud!.Select(d => new
                {
                    d.IdDetalleSolicitud,
                    d.IdExcedente,
                    Excedente = d.ExcedenteAlimentario!.Titulo,
                    d.CantidadSolicitada
                })
            })
            .ToListAsync();

        return Ok(solicitudes);
    }

    // GET: api/Solicitudes/5
    // Consultar una solicitud por su ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetSolicitud(int id)
    {
        var solicitud = await _context.Solicitudes
            .AsNoTracking()
            .Where(s => s.IdSolicitud == id)
            .Select(s => new
            {
                s.IdSolicitud,
                s.CodigoSolicitud,
                s.FechaSolicitud,
                s.Justificacion,
                Estado = s.EstadoSolicitud.ToString(),
                s.UserId,
                Detalles = s.DetallesSolicitud!.Select(d => new
                {
                    d.IdDetalleSolicitud,
                    d.IdExcedente,
                    Excedente = d.ExcedenteAlimentario!.Titulo,
                    d.CantidadSolicitada
                })
            })
            .FirstOrDefaultAsync();

        if (solicitud == null)
        {
            return NotFound("No se encontró la solicitud.");
        }

        return Ok(solicitud);
    }

    // POST: api/Solicitudes
    // Registrar una nueva solicitud
    [HttpPost]
    public async Task<IActionResult> PostSolicitud(
        [FromBody] Solicitud solicitud)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Justificacion))
        {
            return BadRequest(
                "La justificación de la solicitud es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(solicitud.UserId))
        {
            return BadRequest(
                "Debe indicar el usuario beneficiario.");
        }

        var usuarioExiste = await _context.Users
            .AnyAsync(u => u.Id == solicitud.UserId);

        if (!usuarioExiste)
        {
            return BadRequest(
                "El usuario beneficiario indicado no existe.");
        }

        var detalles = solicitud.DetallesSolicitud?.ToList();

        if (detalles == null || detalles.Count == 0)
        {
            return BadRequest(
                "La solicitud debe contener al menos un excedente.");
        }

        if (detalles.Select(d => d.IdExcedente).Distinct().Count()
            != detalles.Count)
        {
            return BadRequest(
                "No se puede repetir un excedente en la misma solicitud.");
        }

        foreach (var detalle in detalles)
        {
            if (detalle.CantidadSolicitada <= 0)
            {
                return BadRequest(
                    "Todas las cantidades solicitadas deben ser mayores a cero.");
            }

            var excedente = await _context.ExcedentesAlimentarios
                .FirstOrDefaultAsync(
                    e => e.IdExcedente == detalle.IdExcedente);

            if (excedente == null)
            {
                return BadRequest(
                    $"No existe el excedente con ID {detalle.IdExcedente}.");
            }

            if (excedente.EstadoExcedente != EstadoExcedente.Disponible &&
                excedente.EstadoExcedente != EstadoExcedente.Reservado)
            {
                return BadRequest(
                    $"El excedente '{excedente.Titulo}' no está disponible para solicitarse.");
            }

            if (detalle.CantidadSolicitada > excedente.CantidadDisponible)
            {
                return BadRequest(
                    $"La cantidad solicitada de '{excedente.Titulo}' supera la cantidad disponible.");
            }
        }

        solicitud.IdSolicitud = 0;
        solicitud.CodigoSolicitud =
            Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        solicitud.FechaSolicitud = DateTime.UtcNow;
        solicitud.EstadoSolicitud = EstadoSolicitud.Pendiente;

        foreach (var detalle in detalles)
        {
            detalle.IdDetalleSolicitud = 0;
            detalle.Solicitud = null;
            detalle.ExcedenteAlimentario = null;
        }

        solicitud.DetallesSolicitud = detalles;

        _context.Solicitudes.Add(solicitud);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetSolicitud),
            new { id = solicitud.IdSolicitud },
            new
            {
                mensaje = "Solicitud creada correctamente.",
                solicitud.IdSolicitud,
                solicitud.CodigoSolicitud,
                solicitud.FechaSolicitud,
                Estado = solicitud.EstadoSolicitud.ToString(),
                solicitud.UserId
            });
    }

    // PUT: api/Solicitudes/5
    // Actualizar el estado de una solicitud
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSolicitud(
        int id,
        [FromBody] Solicitud solicitud)
    {
        if (id != solicitud.IdSolicitud)
        {
            return BadRequest(
                "El ID de la URL no coincide con el ID de la solicitud.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var solicitudExistente = await _context.Solicitudes
            .Include(s => s.DetallesSolicitud!)
            .FirstOrDefaultAsync(s => s.IdSolicitud == id);

        if (solicitudExistente == null)
        {
            return NotFound("No se encontró la solicitud.");
        }

        if (!Enum.IsDefined(typeof(EstadoSolicitud),
                solicitud.EstadoSolicitud))
        {
            return BadRequest("El estado indicado no es válido.");
        }

        if (solicitudExistente.EstadoSolicitud !=
            EstadoSolicitud.Pendiente)
        {
            return BadRequest(
                "Solo se puede cambiar el estado de una solicitud pendiente.");
        }

        if (solicitud.EstadoSolicitud != EstadoSolicitud.Aprobada &&
            solicitud.EstadoSolicitud != EstadoSolicitud.Rechazada &&
            solicitud.EstadoSolicitud != EstadoSolicitud.Cancelada)
        {
            return BadRequest(
                "Desde Pendiente solo se permite aprobar, rechazar o cancelar.");
        }

        // Si se aprueba, validar primero todos los excedentes.
        if (solicitud.EstadoSolicitud == EstadoSolicitud.Aprobada)
        {
            foreach (var detalle in solicitudExistente.DetallesSolicitud!)
            {
                var excedente = await _context.ExcedentesAlimentarios
                    .FirstOrDefaultAsync(
                        e => e.IdExcedente == detalle.IdExcedente);

                if (excedente == null)
                {
                    return BadRequest(
                        $"No existe el excedente con ID {detalle.IdExcedente}.");
                }

                if (excedente.EstadoExcedente != EstadoExcedente.Disponible &&
                    excedente.EstadoExcedente != EstadoExcedente.Reservado)
                {
                    return BadRequest(
                        $"El excedente '{excedente.Titulo}' no está disponible.");
                }

                if (detalle.CantidadSolicitada > excedente.CantidadDisponible)
                {
                    return BadRequest(
                        $"No hay suficiente cantidad disponible de '{excedente.Titulo}'.");
                }
            }

            // Reservar las cantidades de todos los detalles.
            foreach (var detalle in solicitudExistente.DetallesSolicitud!)
            {
                var excedente = await _context.ExcedentesAlimentarios
                    .FirstAsync(
                        e => e.IdExcedente == detalle.IdExcedente);

                excedente.CantidadReservada += detalle.CantidadSolicitada;

                if (excedente.CantidadDisponible == 0)
                {
                    excedente.EstadoExcedente = EstadoExcedente.Reservado;
                }
            }
        }

        solicitudExistente.EstadoSolicitud = solicitud.EstadoSolicitud;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(new
        {
            mensaje = solicitud.EstadoSolicitud == EstadoSolicitud.Aprobada
                ? "Solicitud aprobada e inventario reservado correctamente."
                : "Estado de la solicitud actualizado correctamente.",
            solicitudExistente.IdSolicitud,
            Estado = solicitudExistente.EstadoSolicitud.ToString()
        });
    }

    // DELETE: api/Solicitudes/5
    // Eliminar una solicitud
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSolicitud(int id)
    {
        var solicitud = await _context.Solicitudes
            .Include(s => s.RegistroEntrega)
            .FirstOrDefaultAsync(s => s.IdSolicitud == id);

        if (solicitud == null)
        {
            return NotFound("No se encontró la solicitud.");
        }

        if (solicitud.RegistroEntrega != null)
        {
            return BadRequest(
                "No se puede eliminar una solicitud que tiene un registro de entrega.");
        }

        if (solicitud.EstadoSolicitud == EstadoSolicitud.Aprobada ||
            solicitud.EstadoSolicitud == EstadoSolicitud.Entregada)
        {
            return BadRequest(
                "No se puede eliminar una solicitud aprobada o entregada.");
        }

        _context.Solicitudes.Remove(solicitud);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}