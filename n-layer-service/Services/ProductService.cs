using AutoMapper;
using n_layer_core.Constants;
using n_layer_core.Interfaces.Repositories;
using n_layer_core.Interfaces.Services;
using n_layer_core.Interfaces.UnitOfWorks;
using n_layer_core.Models;
using n_layer_core.Results;
using n_layer_service.Services.Abstractions;
using System.Net;
using static n_layer_core.Contracts.Products.Requests.ProductRequests;
using static n_layer_core.Contracts.Products.Responses.ProductResponses;

namespace n_layer_service.Services
{
    public sealed class ProductService : Service<Product>, IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
            : base(productRepository, unitOfWork)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ServiceResult<List<ProductWithCategoryResponse>>> GetAllProductsWithCategoryAsync()
        {
            var products = await _productRepository.GetProductsWithCategory();
            var responses = _mapper.Map<List<ProductWithCategoryResponse>>(products);
            return ServiceResult<List<ProductWithCategoryResponse>>.Success(responses);
        }

        public async Task<ServiceResult<List<ProductResponse>>> GetAllProductsAsync()
        {
            var result = await base.GetAllAsync();
            var responses = _mapper.Map<List<ProductResponse>>(result.Data);
            return ServiceResult<List<ProductResponse>>.Success(responses);
        }

        public async Task<ServiceResult<ProductResponse>> GetProductByIdAsync(int id)
        {
            var result = await base.GetByIdAsync(id);

            var response = _mapper.Map<ProductResponse>(result.Data);
            return ServiceResult<ProductResponse>.Success(response);
        }

        public async Task<ServiceResult<ProductResponse>> CreateProductAsync(CreateProductRequest request)
        {
            var exists = _productRepository.Where(p => p.Name == request.Name).Any();
            if (exists)
                return ServiceResult<ProductResponse>.Fail(
                    Validation.Product.Messages.NameAlreadyExists,
                    HttpStatusCode.BadRequest);

            var entity = _mapper.Map<Product>(request);
            var addResult = await base.AddAsync(entity);

            var response = _mapper.Map<ProductResponse>(addResult.Data);
            return ServiceResult<ProductResponse>.Success(response, HttpStatusCode.Created);
        }

        public async Task<ServiceResult> UpdateProductAsync(int id, UpdateProductRequest request)
        {
            var existingResult = await base.GetByIdAsync(id);
            var existing = existingResult.Data;
            _mapper.Map(request, existing);

            await base.UpdateAsync(existing);
            return ServiceResult.Success(HttpStatusCode.NoContent);
        }


        public async Task<ServiceResult> DeleteProductAsync(int id)
        {
            var existing = await base.GetByIdAsync(id);

            await base.RemoveAsync(existing.Data);
            return ServiceResult.Success(HttpStatusCode.NoContent);
        }
    }
}
