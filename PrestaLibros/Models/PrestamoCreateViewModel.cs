using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace PrestaLibros.Models;
public class PrestamoCreateViewModel
{
    public int LibroId { get; set; }
    public string LibroTitulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe seleccionar un usuario")]
    [Display(Name = "Usuario")]
    public string UsuarioId { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Fecha de Préstamo")]
    [DataType(DataType.Date)]
    public DateTime FechaPrestamo { get; set; } = DateTime.Now;

    [Required]
    [Display(Name = "Fecha de Devolución")]
    [DataType(DataType.Date)]
    public DateTime FechaDevolucion { get; set; } = DateTime.Now.AddDays(14);

    public List<SelectListItem> Usuarios { get; set; } = new();
}
