using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace PrestaLibros.Data.Repositories.Implementaciones
{
    public class EFOrdenRepository : IOrdenRepository
    {
        private readonly PrestaLibrosDbContext _context;

        public EFOrdenRepository(PrestaLibrosDbContext context)
        {
            _context = context;
        }

        public Orden? GetById(int id)
        {
            return _context.Set<Orden>().Find(id);
        }

        public IEnumerable<Orden> GetAll()
        {
            return _context.Set<Orden>().ToList();
        }

        public void Add(Orden entity)
        {
            _context.Set<Orden>().Add(entity);
        }

        public void Update(Orden entity)
        {
            _context.Set<Orden>().Update(entity);
        }

        public void Delete(int id)
        {
            var orden = GetById(id);
            if (orden != null)
                _context.Set<Orden>().Remove(orden);
        }

        public bool Exists(int id)
        {
            return _context.Set<Orden>().Any(o => o.Id == id);
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public IEnumerable<Orden> GetByUsuarioId(string usuarioId)
        {
            return _context.Set<Orden>()
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Libro)
                .Where(o => o.UsuarioId == usuarioId)
                .OrderByDescending(o => o.FechaOrden)
                .ToList();
        }

        public Orden? GetByIdWithDetalles(int id)
        {
            return _context.Set<Orden>()
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Libro)
                        .ThenInclude(l => l.Autor)
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Libro)
                        .ThenInclude(l => l.Genero)
                .Include(o => o.Usuario)
                .FirstOrDefault(o => o.Id == id);
        }
    }
}
