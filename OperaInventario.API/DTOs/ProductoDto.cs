using System;
using System.Collections.Generic;

namespace OperaInventario.API.DTOs;

    public class ProductoDto
    {
        public int Id { get; set; }

        public string CodigoSku { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public decimal PrecioUnitario { get; set; }

        public int StockActual { get; set; }

        public int StockMinimo { get; set; }

        public int CategoriaId { get; set; }

        public int ProveedorId { get; set; }
    }

