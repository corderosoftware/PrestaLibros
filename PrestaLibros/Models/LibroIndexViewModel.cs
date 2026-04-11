namespace PrestaLibros.Models;

public class LibroIndexViewModel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string AutorNombre { get; set; } = string.Empty;
    public string GeneroNombre { get; set; } = string.Empty;
    public int AnioPublicacion { get; set; }
    public bool Disponible { get; set; }
    public string PrestadoANombre { get; set; } = string.Empty;
}
