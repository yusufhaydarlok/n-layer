using n_layer_core.Interfaces.Entities;

namespace n_layer_core.Models.Abstractions
{
    public abstract class BaseEntity : IAuditEntity
    {
        public int Id { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
    }
}
