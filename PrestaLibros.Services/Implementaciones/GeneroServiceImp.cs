using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Services.Implementaciones
{
    /// <summary>
    /// Implementación del servicio de Géneros con Entity Framework Core.
    /// Proporciona operaciones CRUD para la gestión de géneros persistidos en SQL Server.
    /// </summary>
    public class GeneroServiceImp : IGeneroService
    {
        private readonly PrestaLibrosDbContext _context;

        /// <summary>
        /// Constructor que inyecta el DbContext.
        /// </summary>
        /// <param name="context">Instancia del DbContext inyectada por DI.</param>
        public GeneroServiceImp(PrestaLibrosDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Agrega un nuevo género a la base de datos.
        /// </summary>
        /// <param name="genero">El género a agregar.</param>
        public void Agregar(Genero genero)
        {
            _context.Generos.Add(genero);
            _context.SaveChanges();
        }

        /// <summary>
        /// Actualiza los datos de un género existente.
        /// </summary>
        /// <param name="genero">El género con los datos actualizados.</param>
        public void Actualizar(Genero genero)
        {
            var generoToUpdate = _context.Generos.FirstOrDefault(g => g.Id == genero.Id);

            if (generoToUpdate != null)
            {
                generoToUpdate.Nombre = genero.Nombre;
                generoToUpdate.Descripcion = genero.Descripcion;
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Elimina un género de la base de datos por su Id.
        /// </summary>
        /// <param name="id">El Id del género a eliminar.</param>
        public void Eliminar(int id)
        {
            var generoToDelete = _context.Generos.FirstOrDefault(g => g.Id == id);

            if (generoToDelete != null)
            {
                _context.Generos.Remove(generoToDelete);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Obtiene un género específico por su Id.
        /// </summary>
        /// <param name="id">El Id del género buscado.</param>
        /// <returns>El género encontrado o null si no existe.</returns>
        public Genero? ObtenerPorId(int id)
        {
            return _context.Generos.FirstOrDefault(g => g.Id == id);
        }

        /// <summary>
        /// Obtiene todos los géneros registrados en la base de datos.
        /// </summary>
        /// <returns>Lista de todos los géneros.</returns>
        public List<Genero> ObtenerTodos()
        {
            return _context.Generos.ToList();
        }
    }
}
