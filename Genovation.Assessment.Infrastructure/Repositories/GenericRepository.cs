using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Genovation.Assessment.Infrastructure.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task SaveChangesAsync();
    }

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _ctx;
        private readonly DbSet<T> _db;
        public GenericRepository(AppDbContext ctx)
        {
            _ctx = ctx;
            _db = _ctx.Set<T>();
        }

        public async Task AddAsync(T entity) => await _db.AddAsync(entity);

        public async Task<T?> GetAsync(Guid id) => await _db.FindAsync(id);

        public async Task<IEnumerable<T>> GetAllAsync() => await _db.ToListAsync();

        public void Remove(T entity) => _db.Remove(entity);

        public void Update(T entity) => _db.Update(entity);

        public async Task SaveChangesAsync() => await _ctx.SaveChangesAsync();
    }
}
