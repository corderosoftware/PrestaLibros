using PrestaLibros.Data.Repositories.Interfaces;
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
        #region Consumiendo a través de un repositorio

        private readonly ILibroRepository _repository;

        public LibroServiceImp(ILibroRepository repository) // Inyectar ILibroRepository
        {
            _repository = repository;
        }

        public void Agregar(Libro libro)
        {
            // Validaciones
            ValidarLibro(libro);

            libro.Disponible = true;
            libro.PrestadoA = string.Empty;
            libro.FechaPrestamo = DateTime.Now;

            _repository.Add(libro);
            _repository.SaveChanges();
        }

        public void Actualizar(Libro libro)
        {
            if (!_repository.Exists(libro.Id))
                throw new KeyNotFoundException($"Libro con Id {libro.Id} no existe");

            ValidarLibro(libro);

            _repository.Update(libro);
            _repository.SaveChanges();
        }

        public void Eliminar(int id)
        {
            if (!_repository.Exists(id))
                throw new KeyNotFoundException($"Libro con Id {id} no existe");

            _repository.Delete(id);
            _repository.SaveChanges();
        }

        public Libro ObtenerPorId(int id)
        {
            var libro = _repository.GetById(id);

            if (libro == null)
                throw new KeyNotFoundException($"Libro con Id {id} no existe");

            return libro;
        }

        public List<Libro> ObtenerTodos()
        {
            return _repository.GetAllWithRelations().ToList();
        }

        public void Prestar(int id, string nombreUsuario)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("Debe especificar el nombre de la persona");

            var libro = _repository.GetById(id);

            if (libro == null)
                throw new KeyNotFoundException($"Libro con Id {id} no existe");

            if (!libro.Disponible)
                throw new InvalidOperationException($"El libro '{libro.Titulo}' ya está prestado a {libro.PrestadoA}");

            libro.Disponible = false;
            libro.PrestadoA = nombreUsuario;
            libro.FechaPrestamo = DateTime.Now;

            _repository.Update(libro);
            _repository.SaveChanges();
        }

        public void Devolver(int id)
        {
            var libro = _repository.GetById(id);

            if (libro == null)
                throw new KeyNotFoundException($"Libro con Id {id} no existe");

            if (libro.Disponible)
                throw new InvalidOperationException($"El libro '{libro.Titulo}' no está prestado");

            libro.Disponible = true;
            libro.PrestadoA = string.Empty;

            _repository.Update(libro);
            _repository.SaveChanges();
        }

        private void ValidarLibro(Libro libro)
        {
            if (string.IsNullOrWhiteSpace(libro.Titulo))
                throw new ArgumentException("El título es requerido");

            if (libro.Titulo.Length > 200)
                throw new ArgumentException("El título no puede exceder 200 caracteres");

            if (libro.AnioPublicacion < 1000 || libro.AnioPublicacion > DateTime.Now.Year)
                throw new ArgumentException($"El año debe estar entre 1000 y {DateTime.Now.Year}");

            if (libro.AutorId <= 0)
                throw new ArgumentException("Debe seleccionar un autor válido");

            if (libro.GeneroId <= 0)
                throw new ArgumentException("Debe seleccionar un género válido");
        }

        #endregion

        #region Consumiendo directamente el DbContext (sin repositorio)
        /*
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
        */
        #endregion
    }
}
