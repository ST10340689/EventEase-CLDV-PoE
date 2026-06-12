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

        public async Task<IActionResult> Index(
    string searchString,
    string eventType,
    DateTime? startDate,
    DateTime? endDate,
    bool? availability)
        {
            var bookings = _context.BookingDetailsView.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                bookings = bookings.Where(b =>
                    b.BookingId.ToString().Contains(searchString) ||
                    b.EventName.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(eventType))
            {
                bookings = bookings.Where(b =>
                    b.EventType == eventType);
            }

            if (startDate.HasValue)
            {
                bookings = bookings.Where(b =>
                    b.StartDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                bookings = bookings.Where(b =>
                    b.EndDate <= endDate.Value);
            }

            if (availability.HasValue)
            {
                bookings = bookings.Where(b =>
                    b.IsAvailable == availability.Value);
            }

            return View(await bookings.ToListAsync());
        }
    }
}