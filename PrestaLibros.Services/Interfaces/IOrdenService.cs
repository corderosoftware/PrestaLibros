using PrestaLibros.Entidades;

namespace PrestaLibros.Services.Interfaces
{
    public interface IOrdenService
    {
        Orden CrearOrden(string usuarioId);
        Orden? ObtenerOrdenPorId(int id);
        IEnumerable<Orden> ObtenerOrdenesPorUsuario(string usuarioId);
        void ActualizarEstado(int ordenId, string estado);
    }
}
