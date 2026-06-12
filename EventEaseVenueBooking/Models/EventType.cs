using System.ComponentModel.DataAnnotations;

namespace EventEaseVenueBooking.Models
{
    public class EventType
    {
        [Key]
        public int EventTypeId { get; set; }

        [Required]
        public string TypeName { get; set; }
    }
}