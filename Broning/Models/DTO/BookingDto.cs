using Broning.Models.Domain;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.DTO
{
    public class BookingDto
    {
        public Guid Id { get; set; }

        // Foreign Keys
        public string UserId { get; set; }
        public Guid ServiceId { get; set; }


        public BookingType BookingType { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public Guid? ResourceId { get; set; }

        public Dictionary<string, string> DetailsDict { get; set; } = new();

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

