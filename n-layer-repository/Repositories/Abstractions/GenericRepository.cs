using Microsoft.EntityFrameworkCore;
using n_layer_core.Interfaces.Repositories.Abstractions;
using System.Linq.Expressions;

namespace n_layer_repository.Repositories.Abstractions
{
    public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context = context;
        private readonly DbSet<T> _dbSet = context.Set<T>();

        public Task AddAsync(T entity) => _dbSet.AddAsync(entity).AsTask();
        public Task AddRangeAsync(IEnumerable<T> entities) => _dbSet.AddRangeAsync(entities);
        public Task<bool> AnyAsync(Expression<Func<T, bool>> expression) => _dbSet.AnyAsync(expression);
        public IQueryable<T> GetAll() => _dbSet.AsNoTracking().AsQueryable();
        public Task<T?> GetByIdAsync(int id) => _dbSet.FindAsync(id).AsTask();
        public void Remove(T entity) => _dbSet.Remove(entity);
        public void RemoveRange(IEnumerable<T> entities) => _dbSet.RemoveRange(entities);
        public void Update(T entity) => _dbSet.Update(entity);
        public IQueryable<T> Where(Expression<Func<T, bool>> expression) => _dbSet.Where(expression).AsNoTracking();
    }
}
