using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;
using PlataformaExcedentesAlimentarios.Shared.Enums;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrosEntregaController : ControllerBase
{
    private readonly DataContext _context;

    public RegistrosEntregaController(DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetRegistrosEntrega()
    {
        var registros = await _context.RegistrosEntrega
            .AsNoTracking()
            .Select(r => new
            {
                r.IdRegistroEntrega,
                r.FechaEntrega,
                r.ReceptorNombre,
                r.ReceptorDocumento,
                r.CodigoVerificacion,
                r.Observaciones,
                r.IdSolicitud,
                CodigoSolicitud = r.Solicitud!.CodigoSolicitud,
                EstadoSolicitud = r.Solicitud!.EstadoSolicitud.ToString()
            })
            .ToListAsync();

        return Ok(registros);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRegistroEntrega(int id)
    {
        var registro = await _context.RegistrosEntrega
            .AsNoTracking()
            .Where(r => r.IdRegistroEntrega == id)
            .Select(r => new
            {
                r.IdRegistroEntrega,
                r.FechaEntrega,
                r.ReceptorNombre,
                r.ReceptorDocumento,
                r.CodigoVerificacion,
                r.Observaciones,
                r.IdSolicitud,
                CodigoSolicitud = r.Solicitud!.CodigoSolicitud,
                EstadoSolicitud = r.Solicitud!.EstadoSolicitud.ToString()
            })
            .FirstOrDefaultAsync();

        if (registro == null)
        {
            return NotFound("No se encontró el registro de entrega.");
        }

        return Ok(registro);
    }

    [HttpPost]
    public async Task<IActionResult> PostRegistroEntrega(
        [FromBody] RegistroEntrega registro)
    {
        if (string.IsNullOrWhiteSpace(registro.ReceptorNombre))
        {
            return BadRequest("El nombre del receptor es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(registro.ReceptorDocumento))
        {
            return BadRequest("El documento del receptor es obligatorio.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var solicitud = await _context.Solicitudes
            .Include(s => s.DetallesSolicitud!)
            .FirstOrDefaultAsync(s => s.IdSolicitud == registro.IdSolicitud);

        if (solicitud == null)
        {
            return BadRequest("La solicitud indicada no existe.");
        }

        if (solicitud.EstadoSolicitud != EstadoSolicitud.Aprobada)
        {
            return BadRequest(
                "Solo se pueden registrar entregas de solicitudes aprobadas.");
        }

        var registroExiste = await _context.RegistrosEntrega
            .AnyAsync(r => r.IdSolicitud == registro.IdSolicitud);

        if (registroExiste)
        {
            return BadRequest(
                "La solicitud ya tiene un registro de entrega.");
        }

        if (solicitud.DetallesSolicitud == null ||
            !solicitud.DetallesSolicitud.Any())
        {
            return BadRequest(
                "La solicitud no contiene detalles para entregar.");
        }

       
        foreach (var detalle in solicitud.DetallesSolicitud)
        {
            var excedente = await _context.ExcedentesAlimentarios
                .FirstOrDefaultAsync(
                    e => e.IdExcedente == detalle.IdExcedente);

            if (excedente == null)
            {
                return BadRequest(
                    $"No existe el excedente con ID {detalle.IdExcedente}.");
            }

            if (excedente.CantidadReservada < detalle.CantidadSolicitada)
            {
                return BadRequest(
                    $"La cantidad reservada de '{excedente.Titulo}' es insuficiente para registrar la entrega.");
            }
        }

        
        foreach (var detalle in solicitud.DetallesSolicitud)
        {
            var excedente = await _context.ExcedentesAlimentarios
                .FirstAsync(
                    e => e.IdExcedente == detalle.IdExcedente);

            excedente.CantidadReservada -= detalle.CantidadSolicitada;
            excedente.CantidadEntregada += detalle.CantidadSolicitada;

            if (excedente.CantidadDisponible == 0)
            {
                excedente.EstadoExcedente = EstadoExcedente.Agotado;
            }
            else
            {
                excedente.EstadoExcedente = EstadoExcedente.Disponible;
            }
        }

        
        registro.IdRegistroEntrega = 0;
        registro.FechaEntrega = DateTime.UtcNow;
        registro.CodigoVerificacion ??=
            Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        registro.Solicitud = null;

        _context.RegistrosEntrega.Add(registro);

        solicitud.EstadoSolicitud = EstadoSolicitud.Entregada;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return CreatedAtAction(
            nameof(GetRegistroEntrega),
            new { id = registro.IdRegistroEntrega },
            new
            {
                mensaje = "Entrega registrada correctamente.",
                registro.IdRegistroEntrega,
                registro.FechaEntrega,
                registro.CodigoVerificacion,
                registro.IdSolicitud,
                EstadoSolicitud = solicitud.EstadoSolicitud.ToString()
            });
    }

    
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRegistroEntrega(
        int id,
        [FromBody] RegistroEntrega registro)
    {
        if (id != registro.IdRegistroEntrega)
        {
            return BadRequest(
                "El ID de la URL no coincide con el ID del registro.");
        }

        var existente = await _context.RegistrosEntrega
            .FirstOrDefaultAsync(r => r.IdRegistroEntrega == id);

        if (existente == null)
        {
            return NotFound("No se encontró el registro de entrega.");
        }

        if (string.IsNullOrWhiteSpace(registro.ReceptorNombre))
        {
            return BadRequest("El nombre del receptor es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(registro.ReceptorDocumento))
        {
            return BadRequest("El documento del receptor es obligatorio.");
        }

        
        existente.ReceptorNombre = registro.ReceptorNombre;
        existente.ReceptorDocumento = registro.ReceptorDocumento;
        existente.Observaciones = registro.Observaciones;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Registro de entrega actualizado correctamente.",
            existente.IdRegistroEntrega,
            existente.ReceptorNombre,
            existente.ReceptorDocumento,
            existente.Observaciones
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRegistroEntrega(int id)
    {
        var registro = await _context.RegistrosEntrega
            .FirstOrDefaultAsync(r => r.IdRegistroEntrega == id);

        if (registro == null)
        {
            return NotFound("No se encontró el registro de entrega.");
        }

        return BadRequest(
            "No se permite eliminar un registro de entrega para conservar la trazabilidad del inventario.");
    }
}