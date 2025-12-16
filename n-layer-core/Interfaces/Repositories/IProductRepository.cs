using n_layer_core.Interfaces.Repositories.Abstractions;
using n_layer_core.Models;

namespace n_layer_core.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<List<Product>> GetProductsWithCategory();
    }
}
