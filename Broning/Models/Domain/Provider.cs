using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.Domain
{
    [Index(nameof(UserId))]
    public class Provider
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }

        // For map
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        
    }
}
