using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PrestaLibros.Services.Implementaciones
{
    public class OrdenServiceImp : IOrdenService
    {
        private readonly IOrdenRepository _ordenRepository;
        private readonly ICarritoRepository _carritoRepository;
        private readonly ILibroRepository _libroRepository;

        public OrdenServiceImp(IOrdenRepository ordenRepository, ICarritoRepository carritoRepository, ILibroRepository libroRepository)
        {
            _ordenRepository = ordenRepository;
            _carritoRepository = carritoRepository;
            _libroRepository = libroRepository;
        }

        public Orden CrearOrden(string usuarioId)
        {
            var itemsCarrito = _carritoRepository.GetByUsuarioId(usuarioId).ToList();

            if (!itemsCarrito.Any())
                throw new InvalidOperationException("El carrito está vacío");

            var orden = new Orden
            {
                UsuarioId = usuarioId,
                FechaOrden = DateTime.Now,
                Estado = "Completada"
            };

            decimal total = 0;
            foreach (var item in itemsCarrito)
            {
                var detalle = new OrdenDetalle
                {
                    LibroId = item.LibroId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.Libro.Precio
                };
                orden.Detalles.Add(detalle);
                total += detalle.PrecioUnitario * detalle.Cantidad;

                var libro = _libroRepository.GetById(item.LibroId);
                if (libro != null)
                {
                    libro.Disponible = false;
                    _libroRepository.Update(libro);
                }
            }

            orden.Total = total;

            _ordenRepository.Add(orden);
            _ordenRepository.SaveChanges();
            _libroRepository.SaveChanges();

            _carritoRepository.DeleteByUsuarioId(usuarioId);
            _carritoRepository.SaveChanges();

            return orden;
        }

        public Orden? ObtenerOrdenPorId(int id)
        {
            return _ordenRepository.GetByIdWithDetalles(id);
        }

        public IEnumerable<Orden> ObtenerOrdenesPorUsuario(string usuarioId)
        {
            return _ordenRepository.GetByUsuarioId(usuarioId);
        }

        public void ActualizarEstado(int ordenId, string estado)
        {
            var orden = _ordenRepository.GetById(ordenId);
            if (orden == null)
                throw new KeyNotFoundException("Orden no encontrada");

            orden.Estado = estado;
            _ordenRepository.Update(orden);
            _ordenRepository.SaveChanges();
        }
    }
}
