using System;
using System.Collections.Generic;

namespace OperaInventario.API.Models;

public partial class Proveedore
{
    public int Id { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? Email { get; set; }

    public string? Telefono { get; set; }
}
