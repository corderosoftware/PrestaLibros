using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Data.Repositories.Interfaces
{
    // PrestaLibros.Data/Repositories/Interfaces/IRepository.cs
    public interface IRepository<T> where T : class
    {
        T? GetById(int id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        bool Exists(int id);
        int SaveChanges();
    }

}
