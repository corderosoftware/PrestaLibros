using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Services.Implementaciones;

public class PrestamoServiceImp : IPrestamoService
{
    private readonly IPrestamoRepository _prestamoRepository;
    private readonly ILibroRepository _libroRepository;

    public PrestamoServiceImp(IPrestamoRepository prestamoRepository, ILibroRepository libroRepository)
    {
        _prestamoRepository = prestamoRepository;
        _libroRepository = libroRepository;
    }

    public void CrearPrestamo(int libroId, string usuarioId, DateTime fechaDevolucion)
    {
        var libro = _libroRepository.GetById(libroId);
        if (libro != null && libro.Disponible)
        {
            var prestamo = new Prestamo
            {
                LibroId = libroId,
                UsuarioId = usuarioId,
                FechaPrestamo = DateTime.Now,
                FechaDevolucion = fechaDevolucion,
                Estado = "Prestado"
            };

            _prestamoRepository.Add(prestamo);

            libro.Disponible = false;
            libro.PrestadoA = usuarioId;
            libro.FechaPrestamo = DateTime.Now;
            _libroRepository.Update(libro);

            _prestamoRepository.SaveChanges();
        }
    }

    public void DevolverPrestamo(int prestamoId)
    {
        var prestamo = _prestamoRepository.GetById(prestamoId);
        if (prestamo != null && prestamo.Estado == "Prestado")
        {
            prestamo.Estado = "Devuelto";
            prestamo.FechaDevolucionReal = DateTime.Now;
            _prestamoRepository.Update(prestamo);

            var libro = _libroRepository.GetById(prestamo.LibroId);
            if (libro != null)
            {
                libro.Disponible = true;
                libro.PrestadoA = string.Empty;
                _libroRepository.Update(libro);
            }

            _prestamoRepository.SaveChanges();
        }
    }

    public Prestamo? ObtenerPorId(int id)
    {
        return _prestamoRepository.GetById(id);
    }

    public List<Prestamo> ObtenerTodos()
    {
        return _prestamoRepository.GetAllWithRelations().ToList();
    }

    public List<Prestamo> ObtenerPrestamosActivos()
    {
        return _prestamoRepository.GetPrestamosActivos().ToList();
    }
}
