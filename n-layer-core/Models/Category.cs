using n_layer_core.Models.Abstractions;

namespace n_layer_core.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<Product> Products { get; set; }
    }
}
