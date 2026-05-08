using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseVenueBooking.Data;
using EventEaseVenueBooking.Models;

namespace EventEaseVenueBooking.Controllers
{
    public class BookingDetailsController : Controller
    {
        private readonly EventEaseVenueBookingContext _context;

        public BookingDetailsController(EventEaseVenueBookingContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var bookings = from b in _context.BookingDetailsView
                           select b;

            // Search by BookingId or EventName
            if (!string.IsNullOrEmpty(searchString))
            {
                bookings = bookings.Where(b =>
                    b.BookingId.ToString().Contains(searchString) ||
                    b.EventName.Contains(searchString));
            }

            return View("~/Views/BookingDetails/Index.cshtml", await bookings.ToListAsync());
        }
    }
}