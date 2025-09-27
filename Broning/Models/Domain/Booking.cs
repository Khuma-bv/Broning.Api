using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.Domain
{
    [Index(nameof(UserId))]
    [Index(nameof(ServiceId), nameof(StartTime))]
    public class Booking
    {
        public Guid Id { get; set; }

        // Foreign Keys
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public Guid ServiceId { get; set; }
        public Service Service { get; set; } = null!;


        public BookingType BookingType { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public Guid? ResourceId { get; set; }

        public string Details { get; set; } = "{}";
        // JSON

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }

    public enum BookingType
    {
        TimeSlot,
        DateRange,
        Resource,
        Service,
        HomeService
    }

    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        Completed
    }


}
