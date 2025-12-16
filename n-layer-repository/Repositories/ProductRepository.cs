using Microsoft.EntityFrameworkCore;
using n_layer_core.Interfaces.Repositories;
using n_layer_core.Models;
using n_layer_repository.Repositories.Abstractions;

namespace n_layer_repository.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<List<Product>> GetProductsWithCategory()
        {
            return await _context.Products.Include(x => x.Category).ToListAsync();
        }
    }
}
