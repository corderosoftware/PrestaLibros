using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Services.Implementaciones
{
    /// <summary>
    /// Implementación del servicio de Autores con Entity Framework Core.
    /// Proporciona operaciones CRUD para la gestión de autores persistidos en SQL Server.
    /// </summary>
    public class AutorServiceImp : IAutorService
    {
        private readonly PrestaLibrosDbContext _context;

        /// <summary>
        /// Constructor que inyecta el DbContext.
        /// </summary>
        /// <param name="context">Instancia del DbContext inyectada por DI.</param>
        public AutorServiceImp(PrestaLibrosDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega un nuevo autor a la base de datos.
        /// </summary>
        /// <param name="autor">El autor a agregar.</param>
        public void Agregar(Autor autor)
        {
            _context.Autores.Add(autor);
            _context.SaveChanges();
        }

        /// <summary>
        /// Actualiza los datos de un autor existente.
        /// </summary>
        /// <param name="autor">El autor con los datos actualizados.</param>
        public void Actualizar(Autor autor)
        {
            var autorToUpdate = _context.Autores.FirstOrDefault(a => a.Id == autor.Id);

            if (autorToUpdate != null)
            {
                autorToUpdate.Nombre = autor.Nombre;
                autorToUpdate.Apellido = autor.Apellido;
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Elimina un autor de la base de datos por su Id.
        /// </summary>
        /// <param name="id">El Id del autor a eliminar.</param>
        public void Eliminar(int id)
        {
            var autorToDelete = _context.Autores.FirstOrDefault(a => a.Id == id);

            if (autorToDelete != null)
            {
                _context.Autores.Remove(autorToDelete);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Obtiene un autor específico por su Id.
        /// </summary>
        /// <param name="id">El Id del autor buscado.</param>
        /// <returns>El autor encontrado o null si no existe.</returns>
        public Autor? ObtenerPorId(int id)
        {
            return _context.Autores.FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// Obtiene todos los autores registrados en la base de datos.
        /// </summary>
        /// <returns>Lista de todos los autores.</returns>
        public List<Autor> ObtenerTodos()
        {
            return _context.Autores.ToList();
        }
    }
}
