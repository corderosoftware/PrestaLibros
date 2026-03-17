using System.ComponentModel.DataAnnotations;
using PrestaLibros.Entidades;

namespace PrestaLibros.Models
{
    /// <summary>
    /// ViewModel para la creación de un nuevo libro.
    /// Contiene los datos del formulario más las listas necesarias para los dropdowns.
    /// Incluye validaciones para garantizar datos correctos.
    /// </summary>
    public class LibroCreateViewModel
    {
        /// <summary>
        /// Título del libro.
        /// Validación: Requerido y máximo 200 caracteres.
        /// </summary>
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Identificador del autor del libro.
        /// Validación: Requerido y debe ser un ID válido (mayor que 0).
        /// </summary>
        [Required(ErrorMessage = "Debe seleccionar un autor")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un autor válido")]
        public int AutorId { get; set; }

        /// <summary>
        /// Identificador del género del libro.
        /// Validación: Requerido y debe ser un ID válido (mayor que 0).
        /// </summary>
        [Required(ErrorMessage = "Debe seleccionar un género")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un género válido")]
        public int GeneroId { get; set; }

        /// <summary>
        /// Año de publicación del libro.
        /// Validación: Requerido, debe ser entre 1000 y el año actual.
        /// </summary>
        [Required(ErrorMessage = "El año de publicación es obligatorio")]
        [Range(1000, 2999, ErrorMessage = "El año debe ser válido")]
        public int AnioPublicacion { get; set; }

        /// <summary>
        /// Lista de autores disponibles para el dropdown.
        /// Se popula desde el controlador.
        /// </summary>
        public List<Autor> Autores { get; set; } = new List<Autor>();

        /// <summary>
        /// Lista de géneros disponibles para el dropdown.
        /// Se popula desde el controlador.
        /// </summary>
        public List<Genero> Generos { get; set; } = new List<Genero>();
    }
}
