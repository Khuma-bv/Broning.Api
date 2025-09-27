using Broning.Models.Domain;

namespace Broning.Models.DTO
{
    public class ServiceDto
    {
        public Guid Id { get; set; }
        public Guid ProviderId { get; set; }

        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DurationMinutes { get; set; }
    }
}
