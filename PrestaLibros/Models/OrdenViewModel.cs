using System;
using System.Collections.Generic;

namespace PrestaLibros.Models
{
    public class OrdenViewModel
    {
        public int Id { get; set; }
        public DateTime FechaOrden { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public List<OrdenDetalleViewModel> Detalles { get; set; } = new List<OrdenDetalleViewModel>();
    }
}
