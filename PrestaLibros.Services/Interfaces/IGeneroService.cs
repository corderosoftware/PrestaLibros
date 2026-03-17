using PrestaLibros.Entidades;

namespace PrestaLibros.Services.Interfaces
{
    /// <summary>
    /// Interfaz que define los contratos para operaciones CRUD de Géneros.
    /// Implementa las operaciones básicas: Agregar, Actualizar, Eliminar, Obtener y Listar.
    /// </summary>
    public interface IGeneroService
    {
        /// <summary>
        /// Agrega un nuevo género al repositorio.
        /// </summary>
        /// <param name="genero">Objeto Género a agregar.</param>
        void Agregar(Genero genero);

        /// <summary>
        /// Actualiza los datos de un género existente.
        /// </summary>
        /// <param name="genero">Objeto Género con los datos actualizados.</param>
        void Actualizar(Genero genero);

        /// <summary>
        /// Elimina un género del repositorio por su Id.
        /// </summary>
        /// <param name="id">Id del género a eliminar.</param>
        void Eliminar(int id);

        /// <summary>
        /// Obtiene un género específico por su Id.
        /// </summary>
        /// <param name="id">Id del género buscado.</param>
        /// <returns>Objeto Género si existe, null si no se encuentra.</returns>
        Genero? ObtenerPorId(int id);

        /// <summary>
        /// Obtiene la lista completa de todos los géneros.
        /// </summary>
        /// <returns>Lista de géneros registrados.</returns>
        List<Genero> ObtenerTodos();
    }
}
