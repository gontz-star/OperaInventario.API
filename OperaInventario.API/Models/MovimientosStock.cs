using System;
using System.Collections.Generic;

namespace OperaInventario.API.Models;

public partial class MovimientosStock
{
    public int Id { get; set; }

    public int ProductoId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public int Cantidad { get; set; }

    public DateTime Fecha { get; set; }

    public string? Observacion { get; set; }
}
