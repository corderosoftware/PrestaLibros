namespace PrestaLibros.Entidades
{
    /// <summary>
    /// Entidad que representa un Libro en el sistema de gestión y préstamos.
    /// Incluye información del libro como título, autor, género, año de publicación
    /// y estado de disponibilidad para préstamos.
    /// </summary>
    public class Libro
    {
        /// <summary>
        /// Identificador único del libro.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título del libro.
        /// </summary>
        public string Titulo { get; set; } = string.Empty;

        /// <summary>
        /// Identificador del Autor del libro.
        /// Referencia a la tabla de Autores.
        /// </summary>
        public int AutorId { get; set; }

        /// <summary>
        /// Propiedad de navegación que contiene la referencia al objeto Autor.
        /// Se utiliza para acceder a los datos del autor del libro.
        /// </summary>
        public Autor? Autor { get; set; }

        /// <summary>
        /// Identificador del Género del libro.
        /// Referencia a la tabla de Géneros.
        /// </summary>
        public int GeneroId { get; set; }

        /// <summary>
        /// Propiedad de navegación que contiene la referencia al objeto Género.
        /// Se utiliza para acceder a los datos del género del libro.
        /// </summary>
        public Genero? Genero { get; set; }

        /// <summary>
        /// Año de publicación del libro.
        /// </summary>
        public int AnioPublicacion { get; set; }

        /// <summary>
        /// Indica si el libro está disponible para prestar.
        /// True: disponible, False: ya está prestado.
        /// </summary>
        public bool Disponible { get; set; } = true;

        /// <summary>
        /// Nombre de la persona a quien está prestado el libro.
        /// Vacío si el libro está disponible.
        /// </summary>
        public string PrestadoA { get; set; } = string.Empty;

        /// <summary>
        /// Fecha en la que se realizó el préstamo del libro.
        /// Se actualiza cada vez que se presta.
        /// </summary>
        public DateTime FechaPrestamo { get; set; } = DateTime.Now;
        public decimal Precio { get; set; } = 0;
    }
}
