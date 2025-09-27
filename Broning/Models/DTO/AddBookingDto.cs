using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Broning.Models.DTO
{
    public class AddBookingDto
    {

        public Guid ServiceId { get; set; }


        public BookingType BookingType { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public Guid? ResourceId { get; set; }

        public Dictionary<string, string> DetailsDict { get; set; } = new();


    }
}

