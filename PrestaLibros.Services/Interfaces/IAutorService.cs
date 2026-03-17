using PrestaLibros.Entidades;

namespace PrestaLibros.Services.Interfaces
{
    /// <summary>
    /// Interfaz que define los contratos para operaciones CRUD de Autores.
    /// Implementa las operaciones básicas: Agregar, Actualizar, Eliminar, Obtener y Listar.
    /// </summary>
    public interface IAutorService
    {
        /// <summary>
        /// Agrega un nuevo autor al repositorio.
        /// </summary>
        /// <param name="autor">Objeto Autor a agregar.</param>
        void Agregar(Autor autor);

        /// <summary>
        /// Actualiza los datos de un autor existente.
        /// </summary>
        /// <param name="autor">Objeto Autor con los datos actualizados.</param>
        void Actualizar(Autor autor);

        /// <summary>
        /// Elimina un autor del repositorio por su Id.
        /// </summary>
        /// <param name="id">Id del autor a eliminar.</param>
        void Eliminar(int id);

        /// <summary>
        /// Obtiene un autor específico por su Id.
        /// </summary>
        /// <param name="id">Id del autor buscado.</param>
        /// <returns>Objeto Autor si existe, null si no se encuentra.</returns>
        Autor? ObtenerPorId(int id);

        /// <summary>
        /// Obtiene la lista completa de todos los autores.
        /// </summary>
        /// <returns>Lista de autores registrados.</returns>
        List<Autor> ObtenerTodos();
    }
}
