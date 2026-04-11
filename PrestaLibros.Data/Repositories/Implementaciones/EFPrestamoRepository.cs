using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Repositories.Implementaciones;

public class EFPrestamoRepository : IPrestamoRepository
{
    private readonly PrestaLibrosDbContext _context;

    public EFPrestamoRepository(PrestaLibrosDbContext context)
    {
        _context = context;
    }

    public void Add(Prestamo prestamo)
    {
        _context.Set<Prestamo>().Add(prestamo);
    }

    public void Update(Prestamo prestamo)
    {
        _context.Set<Prestamo>().Update(prestamo);
    }

    public Prestamo? GetById(int id)
    {
        return _context.Set<Prestamo>().Find(id);
    }

    public IEnumerable<Prestamo> GetAll()
    {
        return _context.Set<Prestamo>().ToList();
    }

    public IEnumerable<Prestamo> GetAllWithRelations()
    {
        return _context.Set<Prestamo>()
            .Include(p => p.Libro)
                .ThenInclude(l => l.Autor)
            .Include(p => p.Libro)
                .ThenInclude(l => l.Genero)
            .Include(p => p.Usuario)
            .OrderByDescending(p => p.FechaPrestamo)
            .ToList();
    }

    public IEnumerable<Prestamo> GetPrestamosPorUsuario(string usuarioId)
    {
        return _context.Set<Prestamo>()
            .Include(p => p.Libro)
            .Where(p => p.UsuarioId == usuarioId)
            .ToList();
    }

    public IEnumerable<Prestamo> GetPrestamosActivos()
    {
        return _context.Set<Prestamo>()
            .Include(p => p.Libro)
            .Include(p => p.Usuario)
            .Where(p => p.Estado == "Prestado")
            .ToList();
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
}
