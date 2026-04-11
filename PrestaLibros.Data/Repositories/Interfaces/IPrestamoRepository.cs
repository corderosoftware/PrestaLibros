using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Repositories.Interfaces;

public interface IPrestamoRepository
{
    void Add(Prestamo prestamo);
    void Update(Prestamo prestamo);
    Prestamo? GetById(int id);
    IEnumerable<Prestamo> GetAll();
    IEnumerable<Prestamo> GetAllWithRelations();
    IEnumerable<Prestamo> GetPrestamosPorUsuario(string usuarioId);
    IEnumerable<Prestamo> GetPrestamosActivos();
    int SaveChanges();
}
