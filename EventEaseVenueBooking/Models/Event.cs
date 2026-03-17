using System.ComponentModel.DataAnnotations;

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
        }
    }
