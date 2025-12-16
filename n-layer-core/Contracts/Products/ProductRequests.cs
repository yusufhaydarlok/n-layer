namespace n_layer_core.Contracts.Products.Requests
{
    public static class ProductRequests
    {
        public record CreateProductRequest
        {
            public string Name { get; init; } = null!;
            public decimal Price { get; init; }
            public int Stock { get; init; }
            public int CategoryId { get; init; }
        }

        public record UpdateProductRequest
        {
            public string Name { get; init; } = null!;
            public decimal Price { get; init; }
            public int Stock { get; init; }
            public int CategoryId { get; init; }
        }
    }
}
