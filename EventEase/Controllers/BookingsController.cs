using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchTerm)
        {
            var query = _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(b =>
                    b.BookingID.ToString().Contains(searchTerm) ||
                    (b.Event != null && b.Event.EventName.Contains(searchTerm)));
            }

            var results = await query
                .Select(b => new BookingSearchViewModel
                {
                    BookingID = b.BookingID,
                    BookingNumber = b.BookingNumber,
                    BookingStatus = b.BookingStatus,
                    BookingDate = b.BookingDate,
                    VenueName = b.Venue != null ? b.Venue.VenueName : "",
                    Location = b.Venue != null ? b.Venue.Location : "",
                    EventName = b.Event != null ? b.Event.EventName : "",
                    StartDate = b.Event != null ? b.Event.StartDate : DateTime.MinValue,
                    EndDate = b.Event != null ? b.Event.EndDate : DateTime.MinValue
                })
                .ToListAsync();

            ViewBag.SearchTerm = searchTerm;
            return View(results);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.BookingID == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropDownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (await VenueHasConflictAsync(booking.VenueID, booking.EventID))
            {
                ModelState.AddModelError("", "This venue is already booked for the selected date and time.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(booking.VenueID, booking.EventID);
                return View(booking);
            }

            try
            {
                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This event is already linked to another booking.");
                await LoadDropDownsAsync(booking.VenueID, booking.EventID);
                return View(booking);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            await LoadDropDownsAsync(booking.VenueID, booking.EventID);
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingID) return NotFound();

            if (await VenueHasConflictAsync(booking.VenueID, booking.EventID, booking.BookingID))
            {
                ModelState.AddModelError("", "This venue is already booked for the selected date and time.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(booking.VenueID, booking.EventID);
                return View(booking);
            }

            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Bookings.Any(b => b.BookingID == booking.BookingID))
                    return NotFound();

                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "This event is already linked to another booking.");
                await LoadDropDownsAsync(booking.VenueID, booking.EventID);
                return View(booking);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.BookingID == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropDownsAsync(int? venueId = null, int? eventId = null)
        {
            ViewBag.VenueID = new SelectList(
                await _context.Venues.OrderBy(v => v.VenueName).ToListAsync(),
                "VenueID",
                "VenueName",
                venueId);

            ViewBag.EventID = new SelectList(
                await _context.Events.OrderBy(e => e.EventName).ToListAsync(),
                "EventID",
                "EventName",
                eventId);
        }

        private async Task<bool> VenueHasConflictAsync(int venueId, int eventId, int? currentBookingId = null)
        {
            var selectedEvent = await _context.Events.FindAsync(eventId);
            if (selectedEvent == null) return false;

            return await _context.Bookings
                .Include(b => b.Event)
                .AnyAsync(b =>
                    b.VenueID == venueId &&
                    b.BookingID != currentBookingId &&
                    b.BookingStatus != "Cancelled" &&
                    b.Event != null &&
                    selectedEvent.StartDate < b.Event.EndDate &&
                    selectedEvent.EndDate > b.Event.StartDate);
        }
    }
}