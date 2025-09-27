using Broning.Models.Domain;

namespace Broning.Models.DTO
{
    public class ProviderDto
    {
        public Guid Id { get; set; }

        // Foreign key
        public string UserId { get; set; }

        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }

        // For map
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
