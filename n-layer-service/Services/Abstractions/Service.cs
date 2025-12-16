using Microsoft.EntityFrameworkCore;
using n_layer_core.Interfaces.Repositories.Abstractions;
using n_layer_core.Interfaces.Services.Abstractions;
using n_layer_core.Interfaces.UnitOfWorks;
using n_layer_core.Results;
using System.Linq.Expressions;
using System.Net;

namespace n_layer_service.Services.Abstractions
{
    public class Service<T> : IService<T> where T : class
    {
        protected readonly IGenericRepository<T> Repository;
        protected readonly IUnitOfWork UnitOfWork;

        public Service(IGenericRepository<T> repository, IUnitOfWork unitOfWork)
        {
            Repository = repository;
            UnitOfWork = unitOfWork;
        }

        public async Task<ServiceResult<T>> AddAsync(T entity)
        {
            await Repository.AddAsync(entity);
            await UnitOfWork.CommitAsync();
            return ServiceResult<T>.Success(entity);
        }

        public async Task<ServiceResult<IEnumerable<T>>> AddRangeAsync(IEnumerable<T> entities)
        {
            await Repository.AddRangeAsync(entities);
            await UnitOfWork.CommitAsync();
            return ServiceResult<IEnumerable<T>>.Success(entities);
        }

        public async Task<ServiceResult<bool>> AnyAsync(Expression<Func<T, bool>> expression)
        {
            var result = await Repository.AnyAsync(expression);
            return ServiceResult<bool>.Success(result);
        }

        public async Task<ServiceResult<IEnumerable<T>>> GetAllAsync()
        {
            var result = await Repository.GetAll().ToListAsync();
            return ServiceResult<IEnumerable<T>>.Success(result);
        }

        public async Task<ServiceResult<T?>> GetByIdAsync(int id)
        {
            var entity = await Repository.GetByIdAsync(id);

            if (entity is null)
                return ServiceResult<T?>.Fail($"{typeof(T).Name}({id}) not found", HttpStatusCode.NotFound);

            return ServiceResult<T?>.Success(entity);
        }

        public async Task<ServiceResult> RemoveAsync(T entity)
        {
            Repository.Remove(entity);
            await UnitOfWork.CommitAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RemoveRangeAsync(IEnumerable<T> entities)
        {
            Repository.RemoveRange(entities);
            await UnitOfWork.CommitAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> UpdateAsync(T entity)
        {
            Repository.Update(entity);
            await UnitOfWork.CommitAsync();
            return ServiceResult.Success();
        }

        public IQueryable<T> Where(Expression<Func<T, bool>> expression)
        {
            return Repository.Where(expression);
        }
    }
}
