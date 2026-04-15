using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PrestaLibros.Services.Implementaciones
{
    public class CarritoServiceImp : ICarritoService
    {
        private readonly ICarritoRepository _carritoRepository;
        private readonly ILibroRepository _libroRepository;

        public CarritoServiceImp(ICarritoRepository carritoRepository, ILibroRepository libroRepository)
        {
            _carritoRepository = carritoRepository;
            _libroRepository = libroRepository;
        }

        public void AgregarAlCarrito(string usuarioId, int libroId, int cantidad = 1)
        {
            var libro = _libroRepository.GetById(libroId);
            if (libro == null)
                throw new KeyNotFoundException("El libro no existe");

            if (!libro.Disponible)
                throw new InvalidOperationException("El libro no está disponible para compra");

            var itemExistente = _carritoRepository.GetByUsuarioAndLibro(usuarioId, libroId);

            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
                _carritoRepository.Update(itemExistente);
            }
            else
            {
                var nuevoItem = new CarritoItem
                {
                    UsuarioId = usuarioId,
                    LibroId = libroId,
                    Cantidad = cantidad,
                    FechaAgregado = DateTime.Now
                };
                _carritoRepository.Add(nuevoItem);
            }

            _carritoRepository.SaveChanges();
        }

        public void ActualizarCantidad(int carritoItemId, int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0");

            var item = _carritoRepository.GetById(carritoItemId);
            if (item == null)
                throw new KeyNotFoundException("Item del carrito no encontrado");

            item.Cantidad = cantidad;
            _carritoRepository.Update(item);
            _carritoRepository.SaveChanges();
        }

        public void EliminarDelCarrito(int carritoItemId)
        {
            _carritoRepository.Delete(carritoItemId);
            _carritoRepository.SaveChanges();
        }

        public void VaciarCarrito(string usuarioId)
        {
            _carritoRepository.DeleteByUsuarioId(usuarioId);
            _carritoRepository.SaveChanges();
        }

        public IEnumerable<CarritoItem> ObtenerCarritoPorUsuario(string usuarioId)
        {
            return _carritoRepository.GetByUsuarioId(usuarioId);
        }

        public decimal ObtenerTotalCarrito(string usuarioId)
        {
            var items = _carritoRepository.GetByUsuarioId(usuarioId);
            return items.Sum(i => i.Libro.Precio * i.Cantidad);
        }

        public int ObtenerCantidadItems(string usuarioId)
        {
            var items = _carritoRepository.GetByUsuarioId(usuarioId);
            return items.Sum(i => i.Cantidad);
        }
    }
}
