using Broning.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace Broning.Models.DTO
{
    public class AddProviderDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }

        // For map
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
