using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Entidades;
public class Orden
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public DateTime FechaOrden { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public string Estado { get; set; } = "Pendiente";

    public Usuario? Usuario { get; set; }
    public ICollection<OrdenDetalle> Detalles { get; set; } = new List<OrdenDetalle>();
}
