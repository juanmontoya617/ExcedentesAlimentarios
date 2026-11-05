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

        _context.Solicitudes.Add(solicitud);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = solicitud.IdSolicitud }, solicitud);
    }

    [HttpPut("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Put(int id, [FromBody] Solicitud solicitud)
    {
        if (id != solicitud.IdSolicitud)
        {
            return BadRequest("El ID de la URL no coincide con el ID del modelo.");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Entry(solicitud).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Solicitudes.AnyAsync(s => s.IdSolicitud == id))
            {
                return NotFound($"La solicitud con ID {id} ya no existe.");
            }
            throw;
        }

        return NoContent();
    }

    [HttpPut("{id:int}/estado")]
    [AllowAnonymous]
    public async Task<IActionResult> ActualizarEstado(int id, [FromBody] EstadoDto dto)
    {
        var solicitud = await _context.Solicitudes.FindAsync(id);
        if (solicitud == null)
        {
            return NotFound($"No se encontró la solicitud con ID {id}.");
        }

        if (Enum.TryParse<EstadoSolicitud>(dto.Estado, true, out var nuevoEstado))
        {
            solicitud.EstadoSolicitud = nuevoEstado;
        }
        else
        {
            if (dto.Estado.Equals("Aprobada", StringComparison.OrdinalIgnoreCase))
                solicitud.EstadoSolicitud = EstadoSolicitud.Aprobada;
            else if (dto.Estado.Equals("Rechazada", StringComparison.OrdinalIgnoreCase))
                solicitud.EstadoSolicitud = EstadoSolicitud.Rechazada;
            else if (dto.Estado.Equals("Cancelada", StringComparison.OrdinalIgnoreCase))
                solicitud.EstadoSolicitud = EstadoSolicitud.Cancelada;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Delete(int id)
    {
        var solicitud = await _context.Solicitudes
            .Include(s => s.DetallesSolicitud)
            .FirstOrDefaultAsync(s => s.IdSolicitud == id);

        if (solicitud == null)
        {
            return NotFound($"No se encontró la solicitud con ID {id}.");
        }

        
        var entregasAsociadas = await _context.RegistrosEntrega
            .Where(r => r.IdSolicitud == id)
            .ToListAsync();

        if (entregasAsociadas.Any())
        {
            _context.RegistrosEntrega.RemoveRange(entregasAsociadas);
        }

        
        if (solicitud.DetallesSolicitud != null && solicitud.DetallesSolicitud.Any())
        {
            _context.DetallesSolicitud.RemoveRange(solicitud.DetallesSolicitud);
        }
        else
        {
            var detallesDirectos = await _context.DetallesSolicitud
                .Where(d => d.IdSolicitud == id)
                .ToListAsync();

            if (detallesDirectos.Any())
            {
                _context.DetallesSolicitud.RemoveRange(detallesDirectos);
            }
        }

        
        _context.Solicitudes.Remove(solicitud);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class EstadoDto
{
    public string Estado { get; set; } = string.Empty;
}