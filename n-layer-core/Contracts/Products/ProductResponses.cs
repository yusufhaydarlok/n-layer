using n_layer_core.Contracts.Categories.Responses;

namespace n_layer_core.Contracts.Products.Responses
{
    public static class ProductResponses
    {
        public record ProductResponse
        {
            public int Id { get; init; }
            public string Name { get; init; } = null!;
            public decimal Price { get; init; }
            public int Stock { get; init; }
            public int CategoryId { get; init; }
            public DateTime CreatedDate { get; init; }
            public DateTime? UpdatedDate { get; init; }
        }

        public record ProductWithCategoryResponse : ProductResponse
        {
            public CategoryResponses.CategoryResponse Category { get; init; } = null!;
        }
    }
}
