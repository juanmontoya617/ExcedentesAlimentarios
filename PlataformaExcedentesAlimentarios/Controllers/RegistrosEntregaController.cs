
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;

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
        if (registro.FechaEntrega == default)
        {
            registro.FechaEntrega = DateTime.UtcNow;
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.RegistrosEntrega.Add(registro);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = registro.IdRegistroEntrega },
            registro);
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

        _context.Entry(registro).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.RegistrosEntrega.AnyAsync(
                r => r.IdRegistroEntrega == id))
            {
                return NotFound(
                    $"El registro con ID {id} ya no existe.");
            }

            throw;
        }

        return NoContent();
    }

    // ÚNICAMENTE ADMIN: puede eliminar registros.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var registro = await _context.RegistrosEntrega.FindAsync(id);

        if (registro == null)
        {
            return NotFound(
                $"No se encontró el registro con ID {id}.");
        }

        _context.RegistrosEntrega.Remove(registro);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
