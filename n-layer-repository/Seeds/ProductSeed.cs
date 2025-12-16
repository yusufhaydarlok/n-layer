using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using n_layer_core.Models;

namespace n_layer_repository.Seeds
{
    public class ProductSeed : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product { Id = 1, Name = "iPhone 17 Pro Max", Price = 97777.77m, Stock = 2000, CategoryId = 1 },
                new Product { Id = 2, Name = "iPhone X", Price = 9999.99m, Stock = 2000, CategoryId = 1 },
                new Product { Id = 3, Name = "Tommy Hilfiger Sweatshirt", Price = 1499.99m, Stock = 2000, CategoryId = 2 },
                new Product { Id = 4, Name = "LTB Kot Pantolon", Price = 999.99m, Stock = 2000, CategoryId = 2 },
                new Product { Id = 5, Name = "Çikolatalı Gofret", Price = 10, Stock = 2000, CategoryId = 3 },
                new Product { Id = 6, Name = "Albeni", Price = 15, Stock = 2000, CategoryId = 3 }
            );
        }
    }
}