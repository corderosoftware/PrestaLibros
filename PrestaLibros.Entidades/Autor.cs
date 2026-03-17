namespace PrestaLibros.Entidades
{
    /// <summary>
    /// Entidad que representa un Autor de libros.
    /// Contiene información básica del autor: Id, Nombre y Apellido.
    /// </summary>
    public class Autor
    {
        /// <summary>
        /// Identificador único del autor.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del autor.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Apellido del autor.
        /// </summary>
        public string Apellido { get; set; } = string.Empty;

        /// <summary>
        /// Propiedad calculada que devuelve el nombre completo del autor.
        /// Combina Nombre y Apellido separados por un espacio.
        /// </summary>
        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
    }
}
