using EventEase.Data;
using EventEase.Interfaces;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBlobService _blobService;

        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public EventsController(ApplicationDbContext context, IBlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Events.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FirstOrDefaultAsync(e => e.EventID == id);
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventItem, IFormFile? imageFile)
        {
            if (!IsImageFileValid(imageFile))
            {
                ModelState.AddModelError("", "Please upload a valid image file: .jpg, .jpeg, .png, .gif, or .webp.");
            }

            if (!ModelState.IsValid)
                return View(eventItem);

            if (imageFile != null)
            {
                eventItem.ImageUrl = await _blobService.UploadFileAsync(imageFile, "venue-images");
            }

            _context.Add(eventItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Event created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventItem, IFormFile? imageFile)
        {
            if (id != eventItem.EventID) return NotFound();

            var existingEvent = await _context.Events.FindAsync(id);
            if (existingEvent == null) return NotFound();

            if (!IsImageFileValid(imageFile))
            {
                ModelState.AddModelError("", "Please upload a valid image file: .jpg, .jpeg, .png, .gif, or .webp.");
            }

            if (!ModelState.IsValid)
                return View(eventItem);

            existingEvent.EventName = eventItem.EventName;
            existingEvent.Description = eventItem.Description;
            existingEvent.StartDate = eventItem.StartDate;
            existingEvent.EndDate = eventItem.EndDate;

            if (imageFile != null)
            {
                existingEvent.ImageUrl = await _blobService.UploadFileAsync(imageFile, "venue-images");
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Event updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var eventItem = await _context.Events.FirstOrDefaultAsync(e => e.EventID == id);
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null) return RedirectToAction(nameof(Index));

            bool hasActiveBookings = await _context.Bookings
                .AnyAsync(b => b.EventID == id && b.BookingStatus != "Cancelled");

            if (hasActiveBookings)
            {
                TempData["ErrorMessage"] = "This event cannot be deleted because it is linked to an active booking.";
                return RedirectToAction(nameof(Index));
            }

            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private bool IsImageFileValid(IFormFile? file)
        {
            if (file == null || file.Length == 0) return true;

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }
    }
}