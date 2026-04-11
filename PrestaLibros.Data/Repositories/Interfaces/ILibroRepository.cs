using PrestaLibros.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Data.Repositories.Interfaces;

public interface ILibroRepository : IRepository<Libro>
{
    // Métodos específicos de Libro (consultas especiales)
    IEnumerable<Libro> GetLibrosDisponibles();
    IEnumerable<Libro> GetLibrosPorAutor(int autorId);
    IEnumerable<Libro> GetLibrosPorGenero(int generoId);
    Libro? GetByIdWithRelations(int id);
    IEnumerable<Libro> GetAllWithRelations();
}
