using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrestaLibros.Models;
using System.Diagnostics;

namespace PrestaLibros.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            string errorMessage = "Ha ocurrido un error inesperado.";

            if (exceptionFeature != null)
            {
                _logger.LogError(exceptionFeature.Error,
                    "Error en {Path}: {Message}",
                    exceptionFeature.Path,
                    exceptionFeature.Error.Message);

                errorMessage = exceptionFeature.Error.Message;
            }

            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                ErrorMessage = errorMessage
            });
        }
    }
}
