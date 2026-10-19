
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstablecimientosController : ControllerBase
{
    private readonly DataContext _context;

    public EstablecimientosController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Establecimientos
    // Consultar todos los establecimientos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Establecimiento>>> GetEstablecimientos()
    {
        return Ok(await _context.Establecimientos.ToListAsync());
    }

    // GET: api/Establecimientos/5
    // Consultar un establecimiento por su ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Establecimiento>> GetEstablecimiento(int id)
    {
        var establecimiento = await _context.Establecimientos
            .FindAsync(id);

        if (establecimiento == null)
        {
            return NotFound("No se encontró el establecimiento.");
        }

        return Ok(establecimiento);
    }

    // POST: api/Establecimientos
    // Registrar un establecimiento
    [HttpPost]
    public async Task<ActionResult<Establecimiento>> PostEstablecimiento(
        [FromBody] Establecimiento establecimiento)
    {
        // Validar que el usuario asociado exista
        var usuario = await _context.Users
            .FindAsync(establecimiento.UserId);

        if (usuario == null)
        {
            return BadRequest("El usuario asociado no existe.");
        }

        // Validar que no se repita el NIT y el código de sede
        var existe = await _context.Establecimientos.AnyAsync(e =>
            e.Nit == establecimiento.Nit &&
            e.CodigoSede == establecimiento.CodigoSede);

        if (existe)
        {
            return BadRequest(
                "Ya existe un establecimiento con ese NIT y código de sede.");
        }

        _context.Establecimientos.Add(establecimiento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetEstablecimiento),
            new { id = establecimiento.IdEstablecimiento },
            new
            {
                establecimiento.IdEstablecimiento,
                establecimiento.Nombre,
                establecimiento.Nit,
                establecimiento.CodigoSede,
                establecimiento.Direccion,
                establecimiento.Telefono,
                establecimiento.Ciudad,
                establecimiento.UserId
            });
    }

    // PUT: api/Establecimientos/5
    // Actualizar un establecimiento
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEstablecimiento(
        int id,
        [FromBody] Establecimiento establecimiento)
    {
        if (id != establecimiento.IdEstablecimiento)
        {
            return BadRequest("El ID de la URL no coincide con el ID del establecimiento.");
        }

        var establecimientoExistente = await _context.Establecimientos
            .FindAsync(id);

        if (establecimientoExistente == null)
        {
            return NotFound("No se encontró el establecimiento.");
        }

        // Validar que el usuario asociado exista
        var usuario = await _context.Users
            .FindAsync(establecimiento.UserId);

        if (usuario == null)
        {
            return BadRequest("El usuario asociado no existe.");
        }

        // Validar que el NIT y el código de sede no estén registrados en otro establecimiento
        var existe = await _context.Establecimientos.AnyAsync(e =>
            e.IdEstablecimiento != id &&
            e.Nit == establecimiento.Nit &&
            e.CodigoSede == establecimiento.CodigoSede);

        if (existe)
        {
            return BadRequest(
                "Ya existe otro establecimiento con ese NIT y código de sede.");
        }

        establecimientoExistente.Nombre = establecimiento.Nombre;
        establecimientoExistente.Nit = establecimiento.Nit;
        establecimientoExistente.CodigoSede = establecimiento.CodigoSede;
        establecimientoExistente.Direccion = establecimiento.Direccion;
        establecimientoExistente.Telefono = establecimiento.Telefono;
        establecimientoExistente.Ciudad = establecimiento.Ciudad;
        establecimientoExistente.UserId = establecimiento.UserId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Establecimientos/5
    // Eliminar un establecimiento por su ID
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEstablecimiento(int id)
    {
        var establecimiento = await _context.Establecimientos
            .FindAsync(id);

        if (establecimiento == null)
        {
            return NotFound("No se encontró el establecimiento.");
        }

        _context.Establecimientos.Remove(establecimiento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

