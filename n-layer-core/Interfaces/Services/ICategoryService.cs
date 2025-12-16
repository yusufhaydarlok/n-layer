using n_layer_core.Interfaces.Services.Abstractions;
using n_layer_core.Models;
using n_layer_core.Results;
using static n_layer_core.Contracts.Categories.Responses.CategoryResponses;

namespace n_layer_core.Interfaces.Services
{
    public interface ICategoryService : IService<Category>
    {
        Task<ServiceResult<List<CategoryResponse>>> GetAllCategoriesAsync();
        Task<ServiceResult<CategoryWithProductsResponse>> GetSingleCategoryByIdWithProductsAsync(int categoryId);
    }
}
