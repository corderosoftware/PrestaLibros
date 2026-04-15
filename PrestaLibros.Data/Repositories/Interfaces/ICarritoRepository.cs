using PrestaLibros.Entidades;
using System.Collections.Generic;

namespace PrestaLibros.Data.Repositories.Interfaces
{
    public interface ICarritoRepository : IRepository<CarritoItem>
    {
        IEnumerable<CarritoItem> GetByUsuarioId(string usuarioId);
        CarritoItem? GetByUsuarioAndLibro(string usuarioId, int libroId);
        void DeleteByUsuarioId(string usuarioId);
    }
}
