using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace PrestaLibros.Data.Repositories.Implementaciones
{
    public class EFCarritoRepository : ICarritoRepository
    {
        private readonly PrestaLibrosDbContext _context;

        public EFCarritoRepository(PrestaLibrosDbContext context)
        {
            _context = context;
        }

        public CarritoItem? GetById(int id)
        {
            return _context.Set<CarritoItem>().Find(id);
        }

        public IEnumerable<CarritoItem> GetAll()
        {
            return _context.Set<CarritoItem>().ToList();
        }

        public void Add(CarritoItem entity)
        {
            _context.Set<CarritoItem>().Add(entity);
        }

        public void Update(CarritoItem entity)
        {
            _context.Set<CarritoItem>().Update(entity);
        }

        public void Delete(int id)
        {
            var item = GetById(id);
            if (item != null)
                _context.Set<CarritoItem>().Remove(item);
        }

        public bool Exists(int id)
        {
            return _context.Set<CarritoItem>().Any(c => c.Id == id);
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public IEnumerable<CarritoItem> GetByUsuarioId(string usuarioId)
        {
            return _context.Set<CarritoItem>()
                .Include(c => c.Libro)
                    .ThenInclude(l => l.Autor)
                .Include(c => c.Libro)
                    .ThenInclude(l => l.Genero)
                .Where(c => c.UsuarioId == usuarioId)
                .ToList();
        }

        public CarritoItem? GetByUsuarioAndLibro(string usuarioId, int libroId)
        {
            return _context.Set<CarritoItem>()
                .FirstOrDefault(c => c.UsuarioId == usuarioId && c.LibroId == libroId);
        }

        public void DeleteByUsuarioId(string usuarioId)
        {
            var items = _context.Set<CarritoItem>().Where(c => c.UsuarioId == usuarioId);
            _context.Set<CarritoItem>().RemoveRange(items);
        }
    }
}
