using AutoMapper;
using n_layer_core.Interfaces.Repositories;
using n_layer_core.Interfaces.Services;
using n_layer_core.Interfaces.UnitOfWorks;
using n_layer_core.Models;
using n_layer_core.Results;
using n_layer_service.Services.Abstractions;
using static n_layer_core.Contracts.Categories.Responses.CategoryResponses;

namespace n_layer_service.Services
{
    public sealed class CategoryService : Service<Category>, ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(
            ICategoryRepository categoryRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
            : base(categoryRepository, unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceResult<List<CategoryResponse>>> GetAllCategoriesAsync()
        {
            var result = await base.GetAllAsync();
            var response = _mapper.Map<List<CategoryResponse>>(result.Data);
            return ServiceResult<List<CategoryResponse>>.Success(response);
        }

        public async Task<ServiceResult<CategoryWithProductsResponse>> GetSingleCategoryByIdWithProductsAsync(int categoryId)
        {
            var category = await _categoryRepository.GetSingleCategoryByIdWithProductsAsync(categoryId);
            var response = _mapper.Map<CategoryWithProductsResponse>(category);
            return ServiceResult<CategoryWithProductsResponse>.Success(response);
        }
    }
}
