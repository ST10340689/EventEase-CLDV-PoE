using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseVenueBooking.Models
{
    public class Event
    {
            [Required]
            public int EventId { get; set; }
            [Required]
            public string EventName { get; set; }
            
            public DateTime EventDate { get; set; } 
            [Required]
            public string Description { get; set; }
            public string? ImageURL { get; set; }
            [NotMapped]
            public IFormFile? ImageFile { get; set; }
            public int? EventTypeId { get; set; }
            public EventType? EventType { get; set; }
    }
}