using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Services.Implementaciones
{
    /// <summary>
    /// Implementación del servicio de Libros con Entity Framework Core.
    /// Proporciona operaciones CRUD para la gestión de libros persistidos en SQL Server.
    /// Implementa carga explícita con Include/ThenInclude para relaciones.
    /// </summary>
    public class LibroServiceImp : ILibroService
    {
        private readonly PrestaLibrosDbContext _context;

        /// <summary>
        /// Constructor que inyecta el DbContext.
        /// </summary>
        /// <param name="context">Instancia del DbContext inyectada por DI.</param>
        public LibroServiceImp(PrestaLibrosDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega un nuevo libro a la base de datos.
        /// </summary>
        /// <param name="libro">El libro a agregar.</param>
        public void Agregar(Libro libro)
        {
            _context.Libros.Add(libro);
            _context.SaveChanges();
        }

        /// <summary>
        /// Actualiza los datos de un libro existente.
        /// </summary>
        /// <param name="libro">El libro con los datos actualizados.</param>
        public void Actualizar(Libro libro)
        {
            var libroToUpdate = _context.Libros.FirstOrDefault(l => l.Id == libro.Id);

            if (libroToUpdate != null)
            {
                libroToUpdate.Titulo = libro.Titulo;
                libroToUpdate.AutorId = libro.AutorId;
                libroToUpdate.GeneroId = libro.GeneroId;
                libroToUpdate.AnioPublicacion = libro.AnioPublicacion;
                libroToUpdate.Disponible = libro.Disponible;
                libroToUpdate.PrestadoA = libro.PrestadoA;
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Elimina un libro de la base de datos por su Id.
        /// </summary>
        /// <param name="id">El Id del libro a eliminar.</param>
        public void Eliminar(int id)
        {
            var libroToDelete = _context.Libros.FirstOrDefault(l => l.Id == id);

            if (libroToDelete != null)
            {
                _context.Libros.Remove(libroToDelete);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Obtiene un libro específico por su Id.
        /// Incluye carga explícita de las relaciones Autor y Genero.
        /// </summary>
        /// <param name="id">El Id del libro buscado.</param>
        /// <returns>El libro encontrado con sus relaciones cargadas, o null si no existe.</returns>
        public Libro ObtenerPorId(int id)
        {
            return _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .FirstOrDefault(l => l.Id == id);
        }

        /// <summary>
        /// Obtiene todos los libros registrados en la base de datos.
        /// Incluye carga explícita de las relaciones Autor y Genero para cada libro.
        /// </summary>
        /// <returns>Lista de todos los libros con sus relaciones cargadas.</returns>
        public List<Libro> ObtenerTodos()
        {
            return _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Genero)
                .ToList();
        }

        /// <summary>
        /// Realiza el préstamo de un libro a un usuario.
        /// Solo funciona si el libro está disponible.
        /// </summary>
        /// <param name="id">El Id del libro a prestar.</param>
        /// <param name="nombreUsuario">El nombre del usuario que toma prestado el libro.</param>
        public void Prestar(int id, string nombreUsuario)
        {
            var libroPrestado = _context.Libros.FirstOrDefault(l => l.Id == id);

            if (libroPrestado != null && libroPrestado.Disponible)
            {
                libroPrestado.Disponible = false;
                libroPrestado.PrestadoA = nombreUsuario;
                libroPrestado.FechaPrestamo = DateTime.Now;
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Realiza la devolución de un libro prestado.
        /// Solo funciona si el libro está actualmente prestado.
        /// </summary>
        /// <param name="id">El Id del libro a devolver.</param>
        public void Devolver(int id)
        {
            var libroDevuelto = _context.Libros.FirstOrDefault(l => l.Id == id);

            if (libroDevuelto != null && !libroDevuelto.Disponible)
            {
                libroDevuelto.Disponible = true;
                libroDevuelto.PrestadoA = string.Empty;
                _context.SaveChanges();
            }
        }
    }
}
