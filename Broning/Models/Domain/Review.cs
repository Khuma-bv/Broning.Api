using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.Domain
{
    [Index(nameof(UserId))]
    [Index(nameof(ProviderId), nameof(ServiceId))]
    public class Review
    {
        public Guid Id { get; set; }

        // Foreign Keys
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public Guid ProviderId { get; set; }
        public Provider Provider { get; set; } = null!;

        public Guid ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        public decimal Rating { get; set; }
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}
