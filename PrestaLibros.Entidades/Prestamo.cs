using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Entidades;
public class Prestamo
{
    public int Id { get; set; }
    public int LibroId { get; set; }
    public Libro? Libro { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public Usuario? Usuario { get; set; }
    public DateTime FechaPrestamo { get; set; } = DateTime.Now;
    public DateTime FechaDevolucion { get; set; }
    public DateTime? FechaDevolucionReal { get; set; }
    public string Estado { get; set; } = "Prestado"; // Prestado / Devuelto
}
