using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Entidades;
public class OrdenDetalle
{
    public int Id { get; set; }
    public int OrdenId { get; set; }
    public int LibroId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public Orden? Orden { get; set; }
    public Libro? Libro { get; set; }
}
