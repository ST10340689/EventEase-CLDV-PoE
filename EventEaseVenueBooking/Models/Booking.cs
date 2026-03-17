using System.ComponentModel.DataAnnotations;

namespace EventEaseVenueBooking.Models
{
    public class Booking
    {
        [Required]
        public int BookingId { get; set; }
        [Required]
        public int EventId { get; set; }
        [Required]
        public int VenueId { get; set; }

        public DateTime BookingDate { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
