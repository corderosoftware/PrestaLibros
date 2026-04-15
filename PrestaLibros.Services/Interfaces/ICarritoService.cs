using PrestaLibros.Entidades;
using System.Collections.Generic;

namespace PrestaLibros.Services.Interfaces
{
    public interface ICarritoService
    {
        void AgregarAlCarrito(string usuarioId, int libroId, int cantidad = 1);
        void ActualizarCantidad(int carritoItemId, int cantidad);
        void EliminarDelCarrito(int carritoItemId);
        void VaciarCarrito(string usuarioId);
        IEnumerable<CarritoItem> ObtenerCarritoPorUsuario(string usuarioId);
        decimal ObtenerTotalCarrito(string usuarioId);
        int ObtenerCantidadItems(string usuarioId);
    }
}
