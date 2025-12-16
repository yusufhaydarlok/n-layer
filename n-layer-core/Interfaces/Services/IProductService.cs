using n_layer_core.Interfaces.Services.Abstractions;
using n_layer_core.Models;
using n_layer_core.Results;
using static n_layer_core.Contracts.Products.Requests.ProductRequests;
using static n_layer_core.Contracts.Products.Responses.ProductResponses;

namespace n_layer_core.Interfaces.Services
{
    public interface IProductService : IService<Product>
    {
        Task<ServiceResult<List<ProductResponse>>> GetAllProductsAsync();
        Task<ServiceResult<ProductResponse>> GetProductByIdAsync(int id);
        Task<ServiceResult<List<ProductWithCategoryResponse>>> GetAllProductsWithCategoryAsync();
        Task<ServiceResult<ProductResponse>> CreateProductAsync(CreateProductRequest request);
        Task<ServiceResult> UpdateProductAsync(int id, UpdateProductRequest request);
        Task<ServiceResult> DeleteProductAsync(int id);
    }
}
