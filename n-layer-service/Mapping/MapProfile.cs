using AutoMapper;
using n_layer_core.Contracts.Categories.Responses;
using n_layer_core.Contracts.Products.Requests;
using n_layer_core.Contracts.Products.Responses;
using n_layer_core.Models;

namespace n_layer_service.Mapping
{
    public sealed class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Product, ProductResponses.ProductResponse>();
            CreateMap<Product, ProductResponses.ProductWithCategoryResponse>();
            CreateMap<ProductRequests.CreateProductRequest, Product>();
            CreateMap<ProductRequests.UpdateProductRequest, Product>();

            CreateMap<Category, CategoryResponses.CategoryResponse>();
            CreateMap<Category, CategoryResponses.CategoryWithProductsResponse>();
        }
    }
}
