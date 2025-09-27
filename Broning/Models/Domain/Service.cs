using Microsoft.EntityFrameworkCore;

namespace Broning.Models.Domain
{
    [Index(nameof(ProviderId))]
    public class Service
    {
        public Guid Id { get; set; }

        // Foreign Key
        public Guid ProviderId { get; set; }
        public Provider Provider { get; set; } = null!;

        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DurationMinutes { get; set; }

    }
}
