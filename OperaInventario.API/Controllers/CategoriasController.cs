using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OperaInventario.API.Models;
using Microsoft.EntityFrameworkCore;

namespace OperaInventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly OperaInventarioContext _context;

        public CategoriasController(OperaInventarioContext c)
        {
            _context = c;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoria(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound($"No se encontró la categoría con ID {id}.");
            }

            return Ok(categoria);
        }


        [HttpPost]

        public async Task<ActionResult<Categoria>> PostCategoria([FromBody] Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                return BadRequest("El nombre de la categoría es obligatorio.");
            }

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, categoria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoria(int id, Categoria c)
        {
            if (id != c.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID de la categoria.");
            }
            _context.Entry(c).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Categorias.AnyAsync(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var c = await _context.Categorias.FindAsync(id);
            if (c == null)
            {
                return NotFound();
            }

            _context.Categorias.Remove(c);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
