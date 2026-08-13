using EventEase.Data;
using EventEase.Interfaces;
using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBlobService _blobService;

        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public VenuesController(ApplicationDbContext context, IBlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FirstOrDefaultAsync(v => v.VenueID == id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venue venue, IFormFile? imageFile)
        {
            if (!IsImageFileValid(imageFile))
            {
                ModelState.AddModelError("", "Please upload a valid image file: .jpg, .jpeg, .png, .gif, or .webp.");
            }

            if (!ModelState.IsValid)
                return View(venue);

            if (imageFile != null)
            {
                venue.ImageUrl = await _blobService.UploadFileAsync(imageFile, "venue-images");
            }

            _context.Add(venue);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Venue created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue venue, IFormFile? imageFile)
        {
            if (id != venue.VenueID) return NotFound();

            var existingVenue = await _context.Venues.FindAsync(id);
            if (existingVenue == null) return NotFound();

            if (!IsImageFileValid(imageFile))
            {
                ModelState.AddModelError("", "Please upload a valid image file: .jpg, .jpeg, .png, .gif, or .webp.");
            }

            if (!ModelState.IsValid)
                return View(venue);

            existingVenue.VenueName = venue.VenueName;
            existingVenue.Location = venue.Location;
            existingVenue.Capacity = venue.Capacity;

            if (imageFile != null)
            {
                existingVenue.ImageUrl = await _blobService.UploadFileAsync(imageFile, "venue-images");
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Venue updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FirstOrDefaultAsync(v => v.VenueID == id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return RedirectToAction(nameof(Index));

            bool hasActiveBookings = await _context.Bookings
                .AnyAsync(b => b.VenueID == id && b.BookingStatus != "Cancelled");

            if (hasActiveBookings)
            {
                TempData["ErrorMessage"] = "This venue cannot be deleted because it is linked to an active booking.";
                return RedirectToAction(nameof(Index));
            }

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Venue deleted successfully.";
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