using HotelReservation.Data;
using HotelReservation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.Controllers
{
    [Authorize]
    public class GuestsController : Controller
    {
        private readonly AppDbContext _context;

        public GuestsController(AppDbContext context)
        {
            _context = context;
        }

        // READ: list of guests with a simple search box
        public IActionResult Index(string? search)
        {
            var guests = _context.Guests.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                guests = guests.Where(g => g.FirstName.Contains(search)
                                        || g.LastName.Contains(search)
                                        || g.Email.Contains(search)
                                        || g.Phone.Contains(search));
            }

            ViewBag.Search = search;
            return View(guests.OrderBy(g => g.LastName).ToList());
        }

        public IActionResult Details(int id)
        {
            var guest = _context.Guests.Find(id);
            if (guest == null) return NotFound();

            // Reservation history of this guest
            ViewBag.Reservations = _context.Reservations
                .Where(r => r.GuestId == id)
                .OrderByDescending(r => r.CheckInDate)
                .ToList();
            return View(guest);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Guest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Guest guest)
        {
            if (!ModelState.IsValid)
            {
                return View(guest);   // show the form again with error messages
            }

            _context.Guests.Add(guest);
            _context.SaveChanges();
            TempData["Success"] = "Guest added successfully.";
            return RedirectToAction("Index");
        }

        // UPDATE
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var guest = _context.Guests.Find(id);
            if (guest == null) return NotFound();
            return View(guest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Guest guest)
        {
            if (id != guest.GuestId) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(guest);
            }

            _context.Guests.Update(guest);
            _context.SaveChanges();
            TempData["Success"] = "Guest updated successfully.";
            return RedirectToAction("Index");
        }

        // DELETE
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var guest = _context.Guests.Find(id);
            if (guest == null) return NotFound();
            return View(guest);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var guest = _context.Guests.Find(id);
            if (guest == null) return NotFound();

            // Business rule: a guest with reservations cannot be deleted
            if (_context.Reservations.Any(r => r.GuestId == id))
            {
                TempData["Error"] = "This guest has reservations and cannot be deleted.";
                return RedirectToAction("Index");
            }

            _context.Guests.Remove(guest);
            _context.SaveChanges();
            TempData["Success"] = "Guest deleted.";
            return RedirectToAction("Index");
        }
    }
}
