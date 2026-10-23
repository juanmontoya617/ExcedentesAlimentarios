using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.API.Data;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly DataContext _context;

        public CategoriasController(DataContext context)
        {
            _context = context;
        }

        // GET: api/Categorias
        [HttpGet]
        public async Task<IActionResult> GetCategorias()
        {
            var categorias = await _context.CategoriasAlimento
                .AsNoTracking()
                .Select(c => new
                {
                    c.IdCategoriaAlimento,
                    c.NombreCategoria,
                    c.CondicionConservacion
                })
                .ToListAsync();

            return Ok(categorias);
        }

        // GET: api/Categorias/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoria(int id)
        {
            var categoria = await _context.CategoriasAlimento
                .AsNoTracking()
                .Where(c => c.IdCategoriaAlimento == id)
                .Select(c => new
                {
                    c.IdCategoriaAlimento,
                    c.NombreCategoria,
                    c.CondicionConservacion
                })
                .FirstOrDefaultAsync();

            if (categoria == null)
            {
                return NotFound();
            }

            return Ok(categoria);
        }

        // POST: api/Categorias
        [HttpPost]
        public async Task<IActionResult> PostCategoria(CategoriaAlimento categoria)
        {
            // Validar si ya existe una categoría con el mismo nombre para evitar duplicados
            var existeNombre = await _context.CategoriasAlimento
                .AnyAsync(c => c.NombreCategoria.ToLower() == categoria.NombreCategoria.ToLower());

            if (existeNombre)
            {
                return BadRequest("Ya existe una categoría de alimento con ese nombre.");
            }

            _context.CategoriasAlimento.Add(categoria);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                mensaje = "Categoría creada correctamente.",
                categoria.IdCategoriaAlimento,
                categoria.NombreCategoria,
                categoria.CondicionConservacion
            });
        }

        // PUT: api/Categorias/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoria(int id, CategoriaAlimento categoria)
        {
            if (id != categoria.IdCategoriaAlimento)
            {
                return BadRequest("El ID de la URL no coincide con el de la categoría.");
            }

            var existente = await _context.CategoriasAlimento
                .FirstOrDefaultAsync(c => c.IdCategoriaAlimento == id);

            if (existente == null)
            {
                return NotFound();
            }

            // Validar que si cambia el nombre, no pertenezca a otra categoría ya existente
            var duplicado = await _context.CategoriasAlimento
                .AnyAsync(c => c.NombreCategoria.ToLower() == categoria.NombreCategoria.ToLower() && c.IdCategoriaAlimento != id);

            if (duplicado)
            {
                return BadRequest("Ya existe otra categoría registrada con ese nombre.");
            }

            _context.Entry(existente).CurrentValues.SetValues(categoria);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Categorias/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _context.CategoriasAlimento
                .FirstOrDefaultAsync(c => c.IdCategoriaAlimento == id);

            if (categoria == null)
            {
                return NotFound();
            }

            _context.CategoriasAlimento.Remove(categoria);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}