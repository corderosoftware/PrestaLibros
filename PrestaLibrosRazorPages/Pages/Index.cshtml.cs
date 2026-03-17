using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibrosRazorPages.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILibroService _libroService;

        public List<Libro> Libros { get; set; } = new ();

        //Inyectar servicios necesarios mediante el constructor
        public IndexModel(ILibroService libroservice)
        {
            _libroService = libroservice;
        }

        public void OnGet()
        {
            Libros = _libroService.ObtenerTodos().ToList();
        }
    }
}
