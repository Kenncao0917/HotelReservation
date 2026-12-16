using HotelReservation.Data;
using HotelReservation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.Controllers
{
    // Only the Manager can manage room types and rates
    [Authorize(Roles = "Manager")]
    public class RoomTypesController : Controller
    {
        private readonly AppDbContext _context;

        public RoomTypesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.RoomTypes.OrderBy(t => t.Name).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new RoomType());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomType roomType)
        {
            if (!ModelState.IsValid) return View(roomType);

            _context.RoomTypes.Add(roomType);
            _context.SaveChanges();
            TempData["Success"] = "Room type added.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var roomType = _context.RoomTypes.Find(id);
            if (roomType == null) return NotFound();
            return View(roomType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RoomType roomType)
        {
            if (id != roomType.RoomTypeId) return NotFound();
            if (!ModelState.IsValid) return View(roomType);

            _context.RoomTypes.Update(roomType);
            _context.SaveChanges();
            TempData["Success"] = "Room type updated.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var roomType = _context.RoomTypes.Find(id);
            if (roomType == null) return NotFound();
            return View(roomType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var roomType = _context.RoomTypes.Find(id);
            if (roomType == null) return NotFound();

            if (_context.Rooms.Any(r => r.RoomTypeId == id))
            {
                TempData["Error"] = "Rooms still use this room type, so it cannot be deleted.";
                return RedirectToAction("Index");
            }

            _context.RoomTypes.Remove(roomType);
            _context.SaveChanges();
            TempData["Success"] = "Room type deleted.";
            return RedirectToAction("Index");
        }
    }
}
