using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrestaLibros.Entidades;
using PrestaLibros.Models;
using PrestaLibros.Services.Interfaces;
using System.Linq;
using System.Security.Claims;

namespace PrestaLibros.Controllers
{
    [Authorize]
    public class CarritoController : Controller
    {
        private readonly ICarritoService _carritoService;
        private readonly IOrdenService _ordenService;
        private readonly UserManager<Usuario> _userManager;

        public CarritoController(ICarritoService carritoService, IOrdenService ordenService, UserManager<Usuario> userManager)
        {
            _carritoService = carritoService;
            _ordenService = ordenService;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var items = _carritoService.ObtenerCarritoPorUsuario(usuarioId);

            var viewModel = new CarritoViewModel
            {
                Items = items.Select(i => new CarritoItemViewModel
                {
                    Id = i.Id,
                    LibroId = i.LibroId,
                    Titulo = i.Libro?.Titulo ?? "",
                    Autor = i.Libro?.Autor?.NombreCompleto ?? "",
                    Precio = i.Libro?.Precio ?? 0,
                    Cantidad = i.Cantidad
                }).ToList(),
                Total = _carritoService.ObtenerTotalCarrito(usuarioId)
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Agregar(int libroId, int cantidad = 1)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                _carritoService.AgregarAlCarrito(usuarioId, libroId, cantidad);
                TempData["Success"] = "Libro agregado al carrito";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index", "Libro");
        }

        [HttpPost]
        public IActionResult ActualizarCantidad(int id, int cantidad)
        {
            try
            {
                _carritoService.ActualizarCantidad(id, cantidad);
                TempData["Success"] = "Cantidad actualizada";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            try
            {
                _carritoService.EliminarDelCarrito(id);
                TempData["Success"] = "Libro eliminado del carrito";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Checkout()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var items = _carritoService.ObtenerCarritoPorUsuario(usuarioId);

            if (!items.Any())
            {
                TempData["Error"] = "El carrito está vacío";
                return RedirectToAction("Index");
            }

            var viewModel = new CarritoViewModel
            {
                Items = items.Select(i => new CarritoItemViewModel
                {
                    Id = i.Id,
                    LibroId = i.LibroId,
                    Titulo = i.Libro?.Titulo ?? "",
                    Autor = i.Libro?.Autor?.NombreCompleto ?? "",
                    Precio = i.Libro?.Precio ?? 0,
                    Cantidad = i.Cantidad
                }).ToList(),
                Total = _carritoService.ObtenerTotalCarrito(usuarioId)
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult ConfirmarCompra()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            try
            {
                var orden = _ordenService.CrearOrden(usuarioId);
                TempData["Success"] = "Compra realizada exitosamente";
                return RedirectToAction("Confirmacion", new { id = orden.Id });
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        public IActionResult Confirmacion(int id)
        {
            var orden = _ordenService.ObtenerOrdenPorId(id);

            if (orden == null)
                return NotFound();

            var viewModel = new OrdenViewModel
            {
                Id = orden.Id,
                FechaOrden = orden.FechaOrden,
                Total = orden.Total,
                Estado = orden.Estado,
                Detalles = orden.Detalles.Select(d => new OrdenDetalleViewModel
                {
                    Titulo = d.Libro?.Titulo ?? "",
                    Autor = d.Libro?.Autor?.NombreCompleto ?? "",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList()
            };

            return View(viewModel);
        }

        public IActionResult MisOrdenes()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ordenes = _ordenService.ObtenerOrdenesPorUsuario(usuarioId);

            var viewModel = ordenes.Select(o => new OrdenViewModel
            {
                Id = o.Id,
                FechaOrden = o.FechaOrden,
                Total = o.Total,
                Estado = o.Estado
            }).ToList();

            return View(viewModel);
        }
    }
}
