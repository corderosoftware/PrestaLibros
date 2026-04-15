using System;
using System.Collections.Generic;

namespace PrestaLibros.Models
{
    public class OrdenDetalleViewModel
    {
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
