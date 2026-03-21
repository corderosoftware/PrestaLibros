using PrestaLibros.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Data.Repositories.Interfaces
{
    internal interface ILibroRepository: IRepository<Libro>
    {
        //void Agregar(Libro libro);
        //void Actualizar(Libro libro);
        //void Eliminar(int id);
        //Libro ObtenerPorId(int id);
        //List<Libro> ObtenerTodos();
        void Prestar(int id, string nombreUsuario); //OJO Sacar
        void Devolver(int id); //OJO Sacar

        //Task<User?> FindByIdAsync(int id);
        //Task<User?> FindByEmailAsync(string email);
        //Task<IEnumerable<User>> GetAllAsync();
        //Task AddAsync(User user);
        //Task UpdateAsync(User user);
        //Task DeleteAsync(int id);

    }
}
