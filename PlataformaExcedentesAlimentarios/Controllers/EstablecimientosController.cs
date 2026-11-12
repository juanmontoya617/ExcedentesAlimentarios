
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstablecimientosController : ControllerBase
{
    private readonly DataContext _context;

    public EstablecimientosController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Establecimientos
    // Admin consulta todos; Donante consulta únicamente los propios.
    [HttpGet]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<ActionResult<IEnumerable<Establecimiento>>> GetEstablecimientos()
    {
        if (User.IsInRole("Admin"))
        {
            return Ok(await _context.Establecimientos.ToListAsync());
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Forbid();
        }

        var establecimientos = await _context.Establecimientos
            .Where(e => e.UserId == userId)
            .ToListAsync();

        return Ok(establecimientos);
    }

    // GET: api/Establecimientos/5
    // Donante solamente puede consultar sus propios establecimientos.
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<ActionResult<Establecimiento>> GetEstablecimiento(int id)
    {
        var establecimiento = await _context.Establecimientos
            .FindAsync(id);

        if (establecimiento == null)
        {
            return NotFound("No se encontró el establecimiento.");
        }

        if (User.IsInRole("Donante"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId) ||
                establecimiento.UserId != userId)
            {
                return NotFound("No se encontró el establecimiento.");
            }
        }

        return Ok(establecimiento);
    }

    // POST: api/Establecimientos
    // El propietario del Donante se asigna automáticamente desde el JWT.
    [HttpPost]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<ActionResult<Establecimiento>> PostEstablecimiento(
        [FromBody] Establecimiento establecimiento)
    {
        if (User.IsInRole("Donante"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Forbid();
            }

            // No se confía en el UserId enviado desde el formulario.
            establecimiento.UserId = userId;
        }
        else
        {
            // El administrador debe indicar un usuario responsable válido.
            if (string.IsNullOrWhiteSpace(establecimiento.UserId))
            {
                return BadRequest("Debe indicar el usuario responsable.");
            }

            var usuario = await _context.Users.FindAsync(
                establecimiento.UserId);

            if (usuario == null)
            {
                return BadRequest("El usuario asociado no existe.");
            }
        }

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
    // Donante solo puede editar sus establecimientos y no puede cambiar su propietario.
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<IActionResult> PutEstablecimiento(
        int id,
        [FromBody] Establecimiento establecimiento)
    {
        if (id != establecimiento.IdEstablecimiento)
        {
            return BadRequest(
                "El ID de la URL no coincide con el ID del establecimiento.");
        }

        var establecimientoExistente = await _context.Establecimientos
            .FindAsync(id);

        if (establecimientoExistente == null)
        {
            return NotFound("No se encontró el establecimiento.");
        }

        if (User.IsInRole("Donante"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId) ||
                establecimientoExistente.UserId != userId)
            {
                return NotFound("No se encontró el establecimiento.");
            }

            // Se conserva el propietario original, aunque el cliente
            // intente enviar otro UserId.
        }
        else
        {
            if (string.IsNullOrWhiteSpace(establecimiento.UserId))
            {
                return BadRequest("Debe indicar el usuario responsable.");
            }

            var usuario = await _context.Users.FindAsync(
                establecimiento.UserId);

            if (usuario == null)
            {
                return BadRequest("El usuario asociado no existe.");
            }
        }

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

        if (User.IsInRole("Admin"))
        {
            establecimientoExistente.UserId = establecimiento.UserId;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Establecimientos/5
    // Admin puede eliminar cualquiera; Donante solamente los propios.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Donante")]
    public async Task<IActionResult> DeleteEstablecimiento(int id)
    {
        var establecimiento = await _context.Establecimientos
            .FindAsync(id);

        if (establecimiento == null)
        {
            return NotFound("No se encontró el establecimiento.");
        }

        if (User.IsInRole("Donante"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId) ||
                establecimiento.UserId != userId)
            {
                return NotFound("No se encontró el establecimiento.");
            }
        }

        _context.Establecimientos.Remove(establecimiento);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
