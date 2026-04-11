using Microsoft.AspNetCore.Mvc;
using PrestaLibros.Services.Interfaces;
using PrestaLibros.Entidades;

namespace PrestaLibros.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _libroService;

        public LibrosController(ILibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpGet]
        public ActionResult<List<Libro>> GetAll() => Ok(_libroService.ObtenerTodos());

        [HttpGet("{id}")]
        public ActionResult<Libro> GetById(int id)
        {
            try
            {
                return Ok(_libroService.ObtenerPorId(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Create(Libro libro)
        {
            try
            {
                _libroService.Agregar(libro);
                return CreatedAtAction(nameof(GetById), new { id = libro.Id }, libro);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Libro libro)
        {
            try
            {
                libro.Id = id;
                _libroService.Actualizar(libro);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _libroService.Eliminar(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}