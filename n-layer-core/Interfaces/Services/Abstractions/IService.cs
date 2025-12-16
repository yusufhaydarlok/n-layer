using n_layer_core.Results;
using System.Linq.Expressions;

namespace n_layer_core.Interfaces.Services.Abstractions
{
    public interface IService<T> where T : class
    {
        Task<ServiceResult<T?>> GetByIdAsync(int id);
        Task<ServiceResult<IEnumerable<T>>> GetAllAsync();
        IQueryable<T> Where(Expression<Func<T, bool>> expression);
        Task<ServiceResult<bool>> AnyAsync(Expression<Func<T, bool>> expression);
        Task<ServiceResult<T>> AddAsync(T entity);
        Task<ServiceResult<IEnumerable<T>>> AddRangeAsync(IEnumerable<T> entities);
        Task<ServiceResult> UpdateAsync(T entity);
        Task<ServiceResult> RemoveAsync(T entity);
        Task<ServiceResult> RemoveRangeAsync(IEnumerable<T> entities);
    }
}
