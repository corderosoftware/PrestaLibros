using PrestaLibros.Entidades;
using System.Collections.Generic;

namespace PrestaLibros.Models
{
    public class CarritoViewModel
    {
        public List<CarritoItemViewModel> Items { get; set; } = new List<CarritoItemViewModel>();
        public decimal Total { get; set; }
    }

    public class CarritoItemViewModel
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal => Precio * Cantidad;
    }
}
