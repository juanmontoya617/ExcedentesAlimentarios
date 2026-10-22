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
        public async Task<IActionResult> GetExcedentes()
        {
            var excedentes = await _context.ExcedentesAlimentarios
                .AsNoTracking()
                .Select(e => new
                {
                    e.IdExcedente,
                    e.IdEstablecimiento,
                    e.IdCategoriaAlimento
                })
                .ToListAsync();

            return Ok(excedentes);
        }

        // GET: api/ExcedentesAlimentarios/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetExcedente(int id)
        {
            var excedente = await _context.ExcedentesAlimentarios
                .AsNoTracking()
                .Where(e => e.IdExcedente == id)
                .Select(e => new
                {
                    e.IdExcedente,
                    e.IdEstablecimiento,
                    e.IdCategoriaAlimento
                })
                .FirstOrDefaultAsync();

            if (excedente == null)
            {
                return NotFound();
            }

            return Ok(excedente);
        }

        // POST: api/ExcedentesAlimentarios
        [HttpPost]
        public async Task<IActionResult> PostExcedente(
            ExcedenteAlimentario excedente)
        {
            var establecimientoExiste =
                await _context.Establecimientos.AnyAsync(
                    e => e.IdEstablecimiento ==
                         excedente.IdEstablecimiento);

            if (!establecimientoExiste)
            {
                return BadRequest(
                    "El establecimiento indicado no existe.");
            }

            var categoriaExiste =
                await _context.CategoriasAlimento.AnyAsync(
                    c => c.IdCategoriaAlimento ==
                         excedente.IdCategoriaAlimento);

            if (!categoriaExiste)
            {
                return BadRequest(
                    "La categoría de alimento indicada no existe.");
            }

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

        // PUT: api/ExcedentesAlimentarios/1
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

            var existente = await _context.ExcedentesAlimentarios
                .FirstOrDefaultAsync(e => e.IdExcedente == id);

            if (existente == null)
            {
                return NotFound();
            }

            var establecimientoExiste =
                await _context.Establecimientos.AnyAsync(
                    e => e.IdEstablecimiento ==
                         excedente.IdEstablecimiento);

            if (!establecimientoExiste)
            {
                return BadRequest(
                    "El establecimiento indicado no existe.");
            }

            var categoriaExiste =
                await _context.CategoriasAlimento.AnyAsync(
                    c => c.IdCategoriaAlimento ==
                         excedente.IdCategoriaAlimento);

            if (!categoriaExiste)
            {
                return BadRequest(
                    "La categoría de alimento indicada no existe.");
            }

            _context.Entry(existente).CurrentValues.SetValues(excedente);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/ExcedentesAlimentarios/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExcedente(int id)
        {
            var excedente = await _context.ExcedentesAlimentarios
                .FirstOrDefaultAsync(e => e.IdExcedente == id);

            if (excedente == null)
            {
                return NotFound();
            }

            _context.ExcedentesAlimentarios.Remove(excedente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
