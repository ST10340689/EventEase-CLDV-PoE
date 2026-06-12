using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseVenueBooking.Data;
using EventEaseVenueBooking.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.IO;

namespace EventEaseVenueBooking.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventEaseVenueBookingContext _context;
        private readonly IConfiguration _configuration;

        public EventsController(EventEaseVenueBookingContext context,
                                IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private bool EventExists(int id)
        {
            return _context.Event.Any(e => e.EventId == id);
        }


        // GET: Events
        public async Task<IActionResult> Index()
        {
            return View(await _context.Event.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewBag.EventTypeId = new SelectList(_context.EventType, "EventTypeId", "TypeName");
            return View();
        }

        // POST: Events/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event @event)
        {
            if (ModelState.IsValid)
            {
                // Azure Blob setup
                string connectionString = _configuration["AzureBlobStorage:ConnectionString"];
                string containerName = _configuration["AzureBlobStorage:ContainerName"];

                BlobContainerClient containerClient =
                    new BlobContainerClient(connectionString, containerName);

                await containerClient.CreateIfNotExistsAsync();

                // Upload image if exists
                if (@event.ImageFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() +
                                      Path.GetExtension(@event.ImageFile.FileName);

                    BlobClient blobClient = containerClient.GetBlobClient(fileName);

                    using (var stream = @event.ImageFile.OpenReadStream())
                    {
                        await blobClient.UploadAsync(stream,
                            new BlobHttpHeaders
                            {
                                ContentType = @event.ImageFile.ContentType
                            });
                    }

                    // Save URL
                    @event.ImageURL = blobClient.Uri.ToString();
                }

                _context.Add(@event);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.EventTypeId = new SelectList(_context.EventType, "EventTypeId", "TypeName", @event.EventTypeId);
            return View(@event);
        }

        // POST: Events/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,EventName,EventDate,Description")] Event @event)
        {
            if (id != @event.EventId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.EventId == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Event.FindAsync(id);

            bool hasBookings = await _context.Booking.AnyAsync(b => b.EventId == id);

            if (hasBookings)
            {
                TempData["ErrorMessage"] = "Cannot delete this event because it has active bookings.";
                return RedirectToAction(nameof(Index));
            }

            if (eventItem != null)
            {
                _context.Event.Remove(eventItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Event deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

}
