using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperaInventario.API.Models;
using OperaInventario.API.DTOs;

namespace OperaInventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    
    public class ProductosController : ControllerBase
    {
        private readonly OperaInventarioContext _context;

        public ProductosController(OperaInventarioContext c)
        {
            _context = c;
        }
        [HttpGet]

        public async Task<ActionResult<List<Producto>>> GetProductos()
        {
            var productos = await _context.Productos.ToListAsync();
            var listProd = new List<ProductoDto>();

            foreach (var p in productos)
            {
                listProd.Add(ProductoToDto(p));
            }
            return Ok(listProd);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var p = await _context.Productos.FindAsync(id);

            if (p == null)
            {
                return NotFound($"No se encontró el producto con ID {id}.");
            }

            return Ok(p);
        }


        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto([FromBody] Producto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre))
            {
                return BadRequest("El nombre del producto es obligatorio.");
            }

            _context.Productos.Add(p);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductos), new { id = p.Id }, p);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto p)
        {
            if (id != p.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del producto.");
            }
            _context.Entry(p).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Productos.AnyAsync(e => e.Id == id))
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
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(p);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        private static ProductoDto ProductoToDto(Producto p) =>
        new ProductoDto
        {
            Id = p.Id,
            CodigoSku = p.CodigoSku,
            Nombre = p.Nombre,
            PrecioUnitario = p.PrecioUnitario,
            StockActual = p.StockActual,
            StockMinimo = p.StockMinimo,
            CategoriaId = p.CategoriaId,
            ProveedorId = p.ProveedorId
        };
    }
}
