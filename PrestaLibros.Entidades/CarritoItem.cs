namespace PrestaLibros.Entidades;
public class CarritoItem
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public int LibroId { get; set; }
    public int Cantidad { get; set; }
    public DateTime FechaAgregado { get; set; } = DateTime.Now;

    public Usuario? Usuario { get; set; }
    public Libro? Libro { get; set; }
}
