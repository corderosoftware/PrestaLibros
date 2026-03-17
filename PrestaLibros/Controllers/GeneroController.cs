using Microsoft.AspNetCore.Mvc;
using PrestaLibros.Entidades;
using PrestaLibros.Models;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Controllers
{
    /// <summary>
    /// Controlador que maneja las operaciones CRUD para Géneros literarios.
    /// Proporciona funcionalidades para listar, crear y gestionar géneros en el sistema.
    /// </summary>
    public class GeneroController : Controller
    {
        private readonly IGeneroService _generoService;

        /// <summary>
        /// Constructor que inyecta el servicio de géneros por DI.
        /// </summary>
        public GeneroController(IGeneroService generoService)
        {
            _generoService = generoService;
        }

        /// <summary>
        /// Acción que muestra el listado de todos los géneros registrados.
        /// GET: /Genero/Index
        /// </summary>
        /// <returns>Vista con la lista de géneros.</returns>
        public IActionResult Index()
        {
            // Obtener todos los géneros usando el servicio
            var generos = _generoService.ObtenerTodos();
            return View(generos);
        }

        /// <summary>
        /// Acción GET que muestra el formulario para crear un nuevo género.
        /// GET: /Genero/Create
        /// </summary>
        /// <returns>Vista con el formulario de creación.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            // Crear instancia vacía del ViewModel
            var viewModel = new GeneroCreateViewModel();
            return View(viewModel);
        }

        /// <summary>
        /// Acción POST que procesa la creación de un nuevo género.
        /// Valida los datos del formulario y agrega el género al sistema.
        /// POST: /Genero/Create
        /// </summary>
        /// <param name="viewModel">ViewModel con los datos del formulario que incluye validaciones.</param>
        /// <returns>Redirige al listado de géneros si es exitoso, vuelve a la vista si hay errores.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GeneroCreateViewModel viewModel)
        {
            // Validar que el modelo tenga datos válidos según las anotaciones de validación
            if (ModelState.IsValid)
            {
                // Convertir el ViewModel a la entidad Género
                var genero = new Genero
                {
                    Nombre = viewModel.Nombre,
                    Descripcion = viewModel.Descripcion
                };

                // Agregar el nuevo género al servicio
                _generoService.Agregar(genero);

                // Mostrar mensaje de éxito
                TempData["MsgCreate"] = $"Género: {genero.Nombre} creado exitosamente.";
                return RedirectToAction("Index");
            }

            // Si hay errores de validación, volver a mostrar el formulario con los datos y errores
            return View(viewModel);
        }
    }
}

