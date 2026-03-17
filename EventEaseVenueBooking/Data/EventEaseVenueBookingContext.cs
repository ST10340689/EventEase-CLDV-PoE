using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EventEaseVenueBooking.Models;

namespace EventEaseVenueBooking.Data
{
    public class EventEaseVenueBookingContext : DbContext
    {
        public EventEaseVenueBookingContext (DbContextOptions<EventEaseVenueBookingContext> options)
            : base(options)
        {
        }

        public DbSet<EventEaseVenueBooking.Models.Venue> Venue { get; set; } = default!;
        public DbSet<EventEaseVenueBooking.Models.Booking> Booking { get; set; } = default!;
        public DbSet<EventEaseVenueBooking.Models.Event> Event { get; set; } = default!;
    }
}
