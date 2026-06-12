using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public bool IsAvailable { get; set; } = true;
        public string? ImageURL { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

    }
}
