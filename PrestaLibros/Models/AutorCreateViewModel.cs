using System.ComponentModel.DataAnnotations;

namespace PrestaLibros.Models
{
    /// <summary>
    /// ViewModel para la creación de un nuevo autor.
    /// Contiene validaciones para garantizar que los datos del autor sean correctos.
    /// </summary>
    public class AutorCreateViewModel
    {
        /// <summary>
        /// Nombre del autor.
        /// Validación: Requerido, máximo 100 caracteres.
        /// </summary>
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 2, 
            ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Apellido del autor.
        /// Validación: Requerido, máximo 100 caracteres.
        /// </summary>
        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, MinimumLength = 2, 
            ErrorMessage = "El apellido debe tener entre 2 y 100 caracteres")]
        public string Apellido { get; set; } = string.Empty;
    }
}
