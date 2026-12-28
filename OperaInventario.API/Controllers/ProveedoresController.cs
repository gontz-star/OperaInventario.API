using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OperaInventario.API.Models;
using Microsoft.EntityFrameworkCore;
namespace OperaInventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedoresController : ControllerBase
    {
        private readonly OperaInventarioContext _context;

        public ProveedoresController(OperaInventarioContext c)
        {
            _context = c;
        }

        [HttpGet]
        public async Task<ActionResult<List<Proveedore>>> GetProveedores()
        {
            var proveedores = await _context.Proveedores.ToListAsync();
            return Ok(proveedores);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Proveedore>> GetProveedores(int id)
        {
            var p = await _context.Proveedores.FindAsync(id);

            if (p == null)
            {
                return NotFound($"No se encontró el proveedor con ID {id}.");
            }

            return Ok(p);
        }


        [HttpPost]
        public async Task<ActionResult<Proveedore>> PostProveedor ([FromBody] Proveedore proveedore)
        {
            if (string.IsNullOrWhiteSpace(proveedore.RazonSocial))
            {
                return BadRequest("El nombre del proveedor es obligatorio.");
            }

            _context.Proveedores.Add(proveedore);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProveedores), new { id = proveedore.Id }, proveedore);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedor(int id, Proveedore p)
        {
            if (id != p.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del proveedor.");
            }
            _context.Entry(p).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Proveedores.AnyAsync(e => e.Id == id))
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
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            var p = await _context.Proveedores.FindAsync(id);
            if (p == null)
            {
                return NotFound();
            }

            _context.Proveedores.Remove(p);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
