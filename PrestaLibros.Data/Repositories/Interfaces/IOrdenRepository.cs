using PrestaLibros.Entidades;
using System.Collections.Generic;

namespace PrestaLibros.Data.Repositories.Interfaces
{
    public interface IOrdenRepository : IRepository<Orden>
    {
        IEnumerable<Orden> GetByUsuarioId(string usuarioId);
        Orden? GetByIdWithDetalles(int id);
    }
}
