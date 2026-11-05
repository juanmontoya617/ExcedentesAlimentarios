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

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<RegistroEntrega>>> Get()
    {
        return Ok(await _context.RegistrosEntrega.AsNoTracking().ToListAsync());
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<RegistroEntrega>> Get(int id)
    {
        var registro = await _context.RegistrosEntrega
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRegistroEntrega == id);

        if (registro == null)
        {
            return NotFound($"No se encontró el registro con ID {id}.");
        }

        return Ok(registro);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<RegistroEntrega>> Post([FromBody] RegistroEntrega registro)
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

        return CreatedAtAction(nameof(Get), new { id = registro.IdRegistroEntrega }, registro);
    }

    [HttpPut("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Put(int id, [FromBody] RegistroEntrega registro)
    {
        if (id != registro.IdRegistroEntrega)
        {
            return BadRequest("El ID de la URL no coincide con el ID del modelo.");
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
            if (!await _context.RegistrosEntrega.AnyAsync(r => r.IdRegistroEntrega == id))
            {
                return NotFound($"El registro con ID {id} ya no existe.");
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Delete(int id)
    {
        var registro = await _context.RegistrosEntrega.FindAsync(id);
        if (registro == null)
        {
            return NotFound($"No se encontró el registro con ID {id}.");
        }

        _context.RegistrosEntrega.Remove(registro);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}