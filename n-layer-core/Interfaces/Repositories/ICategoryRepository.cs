using n_layer_core.Interfaces.Repositories.Abstractions;
using n_layer_core.Models;

namespace n_layer_core.Interfaces.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category?> GetSingleCategoryByIdWithProductsAsync(int categoryId);
    }
}
