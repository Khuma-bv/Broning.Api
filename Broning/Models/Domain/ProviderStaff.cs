using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.Domain
{
    [Index(nameof(ProviderId), nameof(UserId))]
    public class ProviderStaff
    {
        public Guid Id { get; set; }

        // FKs
        public Guid ProviderId { get; set; }
        public Provider Provider { get; set; } = null!;
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
