using Microsoft.AspNetCore.Mvc;
using PrestaLibros.Entidades;
using PrestaLibros.Models;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.Controllers
{
    /// <summary>
    /// Controlador que maneja las operaciones para la gestión de libros.
    /// Incluye funcionalidades para listar, crear, editar y prestar libros.
    /// Utiliza ViewModels para manejar la validación y presentación de datos.
    /// </summary>
    public class LibroController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly IAutorService _autorService;
        private readonly IGeneroService _generoService;

        /// <summary>
        /// Constructor que inyecta los servicios por DI.
        /// </summary>
        public LibroController(ILibroService libroService, IAutorService autorService, IGeneroService generoService)
        {
            _libroService = libroService;
            _autorService = autorService;
            _generoService = generoService;
        }

        /// <summary>
        /// Acción que muestra el listado de todos los libros registrados.
        /// GET: /Libro/Index
        /// </summary>
        /// <returns>Vista con la lista de libros.</returns>
        public IActionResult Index()
        {
            var Libros = _libroService.ObtenerTodos();
            return View(Libros);
        }

        /// <summary>
        /// Acción GET que muestra el formulario para crear un nuevo libro.
        /// Carga las listas de autores y géneros disponibles en el ViewModel.
        /// GET: /Libro/Create
        /// </summary>
        /// <returns>Vista con el formulario de creación.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            // Crear el ViewModel con las listas de autores y géneros
            var viewModel = new LibroCreateViewModel
            {
                Autores = _autorService.ObtenerTodos(),
                Generos = _generoService.ObtenerTodos()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Acción POST que procesa la creación de un nuevo libro.
        /// Valida los datos del formulario mediante el ViewModel y agrega el libro al sistema.
        /// POST: /Libro/Create
        /// </summary>
        /// <param name="viewModel">ViewModel con los datos del formulario y validaciones.</param>
        /// <returns>Redirige al listado de libros si es exitoso, vuelve a la vista si hay errores.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LibroCreateViewModel viewModel)
        {
            // Validar que el modelo tenga datos válidos según las anotaciones de validación
            if (ModelState.IsValid)
            {
                // Convertir el ViewModel a la entidad Libro
                var libro = new Libro
                {
                    Titulo = viewModel.Titulo,
                    AutorId = viewModel.AutorId,
                    GeneroId = viewModel.GeneroId,
                    AnioPublicacion = viewModel.AnioPublicacion,
                    Disponible = true,
                    PrestadoA = string.Empty,
                    FechaPrestamo = DateTime.Now
                };

                // Agregar el nuevo libro al servicio
                _libroService.Agregar(libro);

                TempData["MsgCreate"] = $"Libro: {libro.Titulo} creado exitosamente.";
                return RedirectToAction("Index");
            }

            // Si hay errores, recargar las listas de autores y géneros
            viewModel.Autores = _autorService.ObtenerTodos();
            viewModel.Generos = _generoService.ObtenerTodos();

            return View(viewModel);
        }

        /// <summary>
        /// Acción GET que muestra el formulario de edición de un libro existente.
        /// Carga los datos del libro y las listas de autores y géneros en el ViewModel.
        /// GET: /Libro/Edit/5
        /// </summary>
        /// <param name="id">Id del libro a editar.</param>
        /// <returns>Vista con el formulario de edición.</returns>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Obtener el libro existente
            var libro = _libroService.ObtenerPorId(id);
            if (libro == null)
            {
                return NotFound();
            }

            // Crear el ViewModel con los datos del libro y las listas de autores y géneros
            var viewModel = new LibroEditViewModel
            {
                Id = libro.Id,
                Titulo = libro.Titulo,
                AutorId = libro.AutorId,
                GeneroId = libro.GeneroId,
                AnioPublicacion = libro.AnioPublicacion,
                Disponible = libro.Disponible,
                PrestadoA = libro.PrestadoA,
                FechaPrestamo = libro.FechaPrestamo,
                Autores = _autorService.ObtenerTodos(),
                Generos = _generoService.ObtenerTodos()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Acción POST que procesa la actualización de un libro existente.
        /// Valida los datos del ViewModel y actualiza el libro en el sistema.
        /// POST: /Libro/Edit
        /// </summary>
        /// <param name="viewModel">ViewModel con los datos actualizados del libro.</param>
        /// <returns>Redirige al listado de libros si es exitoso, vuelve a la vista si hay errores.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(LibroEditViewModel viewModel)
        {
            // Validar que el modelo tenga datos válidos
            if (ModelState.IsValid)
            {
                // Convertir el ViewModel a la entidad Libro
                var libro = new Libro
                {
                    Id = viewModel.Id,
                    Titulo = viewModel.Titulo,
                    AutorId = viewModel.AutorId,
                    GeneroId = viewModel.GeneroId,
                    AnioPublicacion = viewModel.AnioPublicacion,
                    Disponible = viewModel.Disponible,
                    PrestadoA = viewModel.PrestadoA,
                    FechaPrestamo = viewModel.FechaPrestamo
                };

                // Actualizar el libro en el servicio
                _libroService.Actualizar(libro);

                TempData["MsgEdit"] = $"Libro: {libro.Titulo} actualizado exitosamente.";
                return RedirectToAction("Index");
            }

            // Si hay errores, recargar las listas de autores y géneros
            viewModel.Autores = _autorService.ObtenerTodos();
            viewModel.Generos = _generoService.ObtenerTodos();

            return View(viewModel);
        }

        /// <summary>
        /// Acción GET que muestra el formulario para prestar un libro.
        /// Verifica si el libro existe y está disponible.
        /// GET: /Libro/Prestar/5
        /// </summary>
        /// <param name="id">Id del libro a prestar.</param>
        /// <returns>Vista con el formulario de préstamo.</returns>
        [HttpGet]
        public IActionResult Prestar(int id)
        {
            var libro = _libroService.ObtenerPorId(id);
            if (libro == null)
            {
                return NotFound();
            }
            return View(libro);
        }

        /// <summary>
        /// Acción POST que procesa el préstamo de un libro.
        /// Registra el nombre de la persona a quien se presta el libro.
        /// POST: /Libro/Prestar/5
        /// </summary>
        /// <param name="id">Id del libro a prestar.</param>
        /// <param name="PrestadoA">Nombre de la persona a quien se presta el libro.</param>
        /// <returns>Redirige al listado de libros.</returns>
        [HttpPost]
        public IActionResult Prestar(int id, string PrestadoA)
        {
            var libro = _libroService.ObtenerPorId(id);

            if (libro == null)
            {
                return NotFound();
            }

            // Validar que se haya proporcionado un nombre
            if (string.IsNullOrWhiteSpace(PrestadoA))
            {
                TempData["MsgPrestarError"] = "Debe ingresar el nombre de la persona a quien prestar el libro.";
                return RedirectToAction("Prestar", new { id });
            }

            if (libro.PrestadoA != string.Empty)
            {
                TempData["MsgPrestarError"] = $"El libro: {libro.Titulo} ya está prestado.";
            }
            else
            {
                _libroService.Prestar(id, PrestadoA);
                TempData["MsgPrestar"] = $"Libro: {libro.Titulo} prestado exitosamente a {PrestadoA}.";
            }
            return RedirectToAction("Index");
        }
    }
}
