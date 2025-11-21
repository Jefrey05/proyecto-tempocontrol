using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace TempoControl.DataAccess
{
    // Repositorio Genérico (CRUD base para cualquier entidad)
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        // Buscar por ID
        public T? GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        // Obtener todos
        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        // Buscar con filtro
        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _context.Set<T>().Where(predicate).ToList();
        }

        // Agregar
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        // Actualizar
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }

        // Eliminar
        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }
    }
}
