using PrestaLibros.Entidades;

namespace PrestaLibros.Services.Interfaces
{
    public interface ILibroService
    {
        void Agregar(Libro libro);
        void Actualizar(Libro libro);
        void Eliminar(int id);
        Libro ObtenerPorId(int id);
        List<Libro> ObtenerTodos();
        void Prestar(int id, string nombreUsuario);
        void Devolver(int id);
    }
}
