using Microsoft.AspNetCore.Mvc;
using PrestaLibros.Entidades;
using PrestaLibros.Models;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Controllers
{
    /// <summary>
    /// Controlador que maneja las operaciones CRUD para Autores.
    /// Proporciona funcionalidades para listar, crear y gestionar autores en el sistema.
    /// </summary>
    public class AutorController : Controller
    {
        private readonly IAutorService _autorService;

        /// <summary>
        /// Constructor que inyecta el servicio de autores por DI.
        /// </summary>
        public AutorController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        /// <summary>
        /// Acción que muestra el listado de todos los autores registrados.
        /// GET: /Autor/Index
        /// </summary>
        /// <returns>Vista con la lista de autores.</returns>
        public IActionResult Index()
        {
            // Obtener todos los autores usando el servicio
            var autores = _autorService.ObtenerTodos();
            return View(autores);
        }

        /// <summary>
        /// Acción GET que muestra el formulario para crear un nuevo autor.
        /// GET: /Autor/Create
        /// </summary>
        /// <returns>Vista con el formulario de creación.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            // Crear instancia vacía del ViewModel
            var viewModel = new AutorCreateViewModel();
            return View(viewModel);
        }

        /// <summary>
        /// Acción POST que procesa la creación de un nuevo autor.
        /// Valida los datos del formulario y agrega el autor al sistema.
        /// POST: /Autor/Create
        /// </summary>
        /// <param name="viewModel">ViewModel con los datos del formulario que incluye validaciones.</param>
        /// <returns>Redirige al listado de autores si es exitoso, vuelve a la vista si hay errores.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AutorCreateViewModel viewModel)
        {
            // Validar que el modelo tenga datos válidos según las anotaciones de validación
            if (ModelState.IsValid)
            {
                // Convertir el ViewModel a la entidad Autor
                var autor = new Autor
                {
                    Nombre = viewModel.Nombre,
                    Apellido = viewModel.Apellido
                };

                // Agregar el nuevo autor al servicio
                _autorService.Agregar(autor);

                // Mostrar mensaje de éxito
                TempData["MsgCreate"] = $"Autor: {autor.NombreCompleto} creado exitosamente.";
                return RedirectToAction("Index");
            }

            // Si hay errores de validación, volver a mostrar el formulario con los datos y errores
            return View(viewModel);
        }
    }
}

