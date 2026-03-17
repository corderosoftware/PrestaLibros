using System.ComponentModel.DataAnnotations;

namespace PrestaLibros.Models
{
    /// <summary>
    /// ViewModel para la creación de un nuevo género literario.
    /// Contiene validaciones para garantizar que los datos del género sean correctos.
    /// </summary>
    public class GeneroCreateViewModel
    {
        /// <summary>
        /// Nombre del género literario.
        /// Validación: Requerido, máximo 100 caracteres.
        /// Ejemplos: Novela, Ciencia Ficción, Ensayo, etc.
        /// </summary>
        [Required(ErrorMessage = "El nombre del género es obligatorio")]
        [StringLength(100, MinimumLength = 3, 
            ErrorMessage = "El nombre del género debe tener entre 3 y 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada del género literario.
        /// Validación: Opcional pero si se proporciona, máximo 500 caracteres.
        /// </summary>
        [StringLength(500, 
            ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;
    }
}
