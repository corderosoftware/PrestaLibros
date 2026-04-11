using PrestaLibros.Entidades;

namespace PrestaLibros.Services.Interfaces;

public interface IPrestamoService
{
    void CrearPrestamo(int libroId, string usuarioId, DateTime fechaDevolucion);
    void DevolverPrestamo(int prestamoId);
    Prestamo? ObtenerPorId(int id);
    List<Prestamo> ObtenerTodos();
    List<Prestamo> ObtenerPrestamosActivos();
}
