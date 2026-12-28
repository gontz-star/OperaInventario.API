using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OperaInventario.API.Models;
namespace OperaInventario.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    
    public class MovimientosStockController : ControllerBase
    {
        public readonly OperaInventarioContext _context;

        public MovimientosStockController(OperaInventarioContext c)
        {
            _context = c;
        }
        [HttpGet]

        public async Task<ActionResult<List<MovimientosStock>>> getMovimientosStock()
        {
            var m = await _context.MovimientosStocks.ToListAsync();


            return Ok(m);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<MovimientosStock>> GetMovimiento(int id)
        {
            var m = await _context.MovimientosStocks.FindAsync(id);

            if (m == null)
            {
                return NotFound("no se encontro el movimiento con id");
            }

            return Ok (m);
        }
        [HttpPost]
        public async Task <ActionResult<MovimientosStock>> PostMovimiento([FromBody] MovimientosStock movimientos)
        {
            var p = await _context.Productos.FindAsync(movimientos.ProductoId);

           

            if (p == null)
            {
                return NotFound("el producto del movimiento no existe");
            }

            if (movimientos.Cantidad < 1)
            {
                return BadRequest("la cantidad debe ser mayor a 0");
            }

            if (movimientos.TipoMovimiento == "Entrada")
            {
                p.StockActual = p.StockActual + movimientos.Cantidad;

            }else if (movimientos.TipoMovimiento == "Salida")
            {
                if (p.StockActual < movimientos.Cantidad)
                {

                    return BadRequest("Stock Insuficiente");
                }
                p.StockActual = p.StockActual - movimientos.Cantidad;
            }
            else
            {
                return BadRequest("el movimiento debe ser de Entrada o Salida");
            }
            _context.MovimientosStocks.Add(movimientos);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMovimiento), new { id = movimientos.Id }, movimientos);

           
        }
        
    }
}
