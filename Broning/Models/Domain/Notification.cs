using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.Domain
{
    [Index(nameof(UserId))]
    public class Notification
    {
        public Guid Id { get; set; }

        // FKs
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public string? Message { get; set; }
        public NotificationStatus Status { get; set; } = NotificationStatus.Sent;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum NotificationStatus
    {
        Sent,
        Read
    }
}
