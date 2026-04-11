using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrestaLibros.Entidades;
using PrestaLibros.Models;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PrestamoController : Controller
    {
        private readonly IPrestamoService _prestamoService;
        private readonly ILibroService _libroService;
        private readonly UserManager<Usuario> _userManager;

        public PrestamoController(IPrestamoService prestamoService, ILibroService libroService, UserManager<Usuario> userManager)
        {
            _prestamoService = prestamoService;
            _libroService = libroService;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var prestamos = _prestamoService.ObtenerTodos();
            return View(prestamos);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int libroId)
        {
            var libro = _libroService.ObtenerPorId(libroId);
            if (libro == null || !libro.Disponible)
            {
                TempData["Error"] = "El libro no está disponible para préstamo.";
                return RedirectToAction("Index", "Libro");
            }

            // Obtener solo usuarios con rol "Usuario"
            var usuariosConRol = await _userManager.GetUsersInRoleAsync("Usuario");

            if (!usuariosConRol.Any())
            {
                TempData["Error"] = "No hay usuarios registrados con rol 'Usuario' para prestar libros.";
                return RedirectToAction("Index", "Libro");
            }

            var viewModel = new PrestamoCreateViewModel
            {
                LibroId = libro.Id,
                LibroTitulo = libro.Titulo,
                Usuarios = usuariosConRol.Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = $"{u.Nombre} {u.Apellido} ({u.Email})"
                }).OrderBy(u => u.Text).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PrestamoCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Verificar que el usuario seleccionado tenga rol "Usuario"
                var usuario = await _userManager.FindByIdAsync(viewModel.UsuarioId);
                if (usuario == null || !await _userManager.IsInRoleAsync(usuario, "Usuario"))
                {
                    TempData["Error"] = "El usuario seleccionado no es válido o no tiene el rol 'Usuario'.";
                    return RedirectToAction("Create", new { libroId = viewModel.LibroId });
                }

                _prestamoService.CrearPrestamo(viewModel.LibroId, viewModel.UsuarioId, viewModel.FechaDevolucion);

                var libro = _libroService.ObtenerPorId(viewModel.LibroId);

                TempData["Success"] = $"Libro '{libro?.Titulo}' prestado a {usuario.Nombre} {usuario.Apellido} hasta {viewModel.FechaDevolucion:dd/MM/yyyy}";
                return RedirectToAction("Index");
            }

            // Recargar usuarios con rol "Usuario" en caso de error
            var usuariosConRol = await _userManager.GetUsersInRoleAsync("Usuario");
            viewModel.Usuarios = usuariosConRol.Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = $"{u.Nombre} {u.Apellido} ({u.Email})"
            }).OrderBy(u => u.Text).ToList();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Devolver(int id)
        {
            _prestamoService.DevolverPrestamo(id);
            TempData["Success"] = "Libro devuelto exitosamente.";
            return RedirectToAction("Index");
        }
    }
}