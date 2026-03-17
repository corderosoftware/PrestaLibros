using System.ComponentModel.DataAnnotations;
using PrestaLibros.Entidades;

namespace PrestaLibros.Models
{
    /// <summary>
    /// ViewModel para la edición de un libro existente.
    /// Hereda las propiedades de validación de LibroCreateViewModel
    /// y agrega el Id necesario para identificar qué libro se está editando.
    /// </summary>
    public class LibroEditViewModel : LibroCreateViewModel
    {
        /// <summary>
        /// Identificador único del libro que se está editando.
        /// Validación: Requerido y debe ser mayor que 0.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        /// <summary>
        /// Indica si el libro está disponible para prestar.
        /// Se mantiene para preservar el estado del libro.
        /// </summary>
        public bool Disponible { get; set; } = true;

        /// <summary>
        /// Nombre de la persona a quien está prestado el libro (si aplica).
        /// </summary>
        public string PrestadoA { get; set; } = string.Empty;

        /// <summary>
        /// Fecha del préstamo del libro.
        /// </summary>
        public DateTime FechaPrestamo { get; set; } = DateTime.Now;
    }
}
