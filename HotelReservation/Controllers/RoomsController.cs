using HotelReservation.Data;
using HotelReservation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Controllers
{
    [Authorize]
    public class RoomsController : Controller
    {
        private readonly AppDbContext _context;

        public RoomsController(AppDbContext context)
        {
            _context = context;
        }

        // Receptionist and Manager can view rooms
        public IActionResult Index()
        {
            var rooms = _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToList();
            return View(rooms);
        }

        // Only the Manager can add, edit or delete rooms
        [Authorize(Roles = "Manager")]
        [HttpGet]
        public IActionResult Create()
        {
            LoadRoomTypes();
            return View(new Room());
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Room room)
        {
            if (_context.Rooms.Any(r => r.RoomNumber == room.RoomNumber))
            {
                ModelState.AddModelError("RoomNumber", "This room number already exists.");
            }

            if (!ModelState.IsValid)
            {
                LoadRoomTypes(room.RoomTypeId);
                return View(room);
            }

            _context.Rooms.Add(room);
            _context.SaveChanges();
            TempData["Success"] = "Room added.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Manager")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room == null) return NotFound();
            LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Room room)
        {
            if (id != room.RoomId) return NotFound();

            if (_context.Rooms.Any(r => r.RoomNumber == room.RoomNumber && r.RoomId != id))
            {
                ModelState.AddModelError("RoomNumber", "This room number already exists.");
            }

            if (!ModelState.IsValid)
            {
                LoadRoomTypes(room.RoomTypeId);
                return View(room);
            }

            _context.Rooms.Update(room);
            _context.SaveChanges();
            TempData["Success"] = "Room updated.";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Manager")]
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var room = _context.Rooms.Include(r => r.RoomType).FirstOrDefault(r => r.RoomId == id);
            if (room == null) return NotFound();
            return View(room);
        }

        [Authorize(Roles = "Manager")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var room = _context.Rooms.Find(id);
            if (room == null) return NotFound();

            if (_context.Reservations.Any(r => r.RoomId == id))
            {
                TempData["Error"] = "This room has reservations and cannot be deleted. Set it to Maintenance instead.";
                return RedirectToAction("Index");
            }

            _context.Rooms.Remove(room);
            _context.SaveChanges();
            TempData["Success"] = "Room deleted.";
            return RedirectToAction("Index");
        }

        // Fills the Room Type drop-down list
        private void LoadRoomTypes(int? selected = null)
        {
            ViewBag.RoomTypes = new SelectList(_context.RoomTypes.OrderBy(t => t.Name).ToList(),
                                               "RoomTypeId", "Name", selected);
        }
    }
}
