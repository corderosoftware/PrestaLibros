namespace PrestaLibros.Entidades
{
    /// <summary>
    /// Entidad que representa un Género literario.
    /// Ejemplos: Novela, Ciencia Ficción, Ensayo, Drama, Terror, etc.
    /// </summary>
    public class Genero
    {
        /// <summary>
        /// Identificador único del género.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del género literario (ej: Novela, Ciencia Ficción).
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada del género.
        /// Proporciona más contexto sobre las características del género.
        /// </summary>
        public string Descripcion { get; set; } = string.Empty;
    }
}
