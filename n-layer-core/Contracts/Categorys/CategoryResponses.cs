using n_layer_core.Contracts.Products.Responses;

namespace n_layer_core.Contracts.Categories.Responses
{
    public static class CategoryResponses
    {
        public record CategoryResponse
        {
            public int Id { get; init; }
            public string Name { get; init; } = null!;
            public DateTime CreatedDate { get; init; }
            public DateTime? UpdatedDate { get; init; }
        }

        public record CategoryWithProductsResponse : CategoryResponse
        {
            public List<ProductResponses.ProductResponse> Products { get; init; } = new();
        }
    }
}
