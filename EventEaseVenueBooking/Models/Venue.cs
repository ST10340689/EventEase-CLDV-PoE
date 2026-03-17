using System.ComponentModel.DataAnnotations;

namespace EventEaseVenueBooking.Models
{
    public class Venue
    {
    public int VenueId { get; set; }
        [Required]
        public string VenueName { get; set; }
        [Required]
        public string Location { get; set; }

        [Range (1, 10000)]
        public int Capacity { get; set; }
        [Url]
        public string ImageURL { get; set; }
    }
}
