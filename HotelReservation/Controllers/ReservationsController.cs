using HotelReservation.Data;
using HotelReservation.Models;
using HotelReservation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------------
        // READ
        // ------------------------------------------------------------
        public IActionResult Index(string? status)
        {
            var reservations = _context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room).ThenInclude(room => room!.RoomType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                reservations = reservations.Where(r => r.Status == status);
            }

            ViewBag.SelectedStatus = status;
            return View(reservations.OrderByDescending(r => r.CheckInDate).ToList());
        }

        public IActionResult Details(int id)
        {
            var reservation = _context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room).ThenInclude(room => room!.RoomType)
                .Include(r => r.Payments)
                .FirstOrDefault(r => r.ReservationId == id);

            if (reservation == null) return NotFound();
            return View(reservation);
        }

        // ------------------------------------------------------------
        // ROOM AVAILABILITY CHECKING
        // ------------------------------------------------------------
        public IActionResult Availability(DateTime? checkIn, DateTime? checkOut, int? roomTypeId)
        {
            var vm = new AvailabilityViewModel
            {
                CheckIn = checkIn,
                CheckOut = checkOut,
                RoomTypeId = roomTypeId
            };
            ViewBag.RoomTypes = new SelectList(_context.RoomTypes.OrderBy(t => t.Name).ToList(),
                                               "RoomTypeId", "Name", roomTypeId);

            if (checkIn.HasValue && checkOut.HasValue)
            {
                if (checkOut.Value.Date <= checkIn.Value.Date)
                {
                    ModelState.AddModelError("", "Check-out date must be after the check-in date.");
                }
                else
                {
                    // Rooms under Maintenance are never offered
                    var rooms = _context.Rooms
                        .Include(r => r.RoomType)
                        .Where(r => r.Status != "Maintenance"
                                 && (roomTypeId == null || r.RoomTypeId == roomTypeId))
                        .OrderBy(r => r.RoomNumber)
                        .ToList();

                    // Keep only the rooms with no overlapping reservation
                    vm.AvailableRooms = rooms
                        .Where(r => IsRoomAvailable(r.RoomId, checkIn.Value, checkOut.Value, null))
                        .ToList();
                    vm.Searched = true;
                }
            }
            return View(vm);
        }

        // ------------------------------------------------------------
        // CREATE
        // ------------------------------------------------------------
        [HttpGet]
        public IActionResult Create(int? roomId, DateTime? checkIn, DateTime? checkOut, int? guestId)
        {
            var reservation = new Reservation
            {
                CheckInDate = checkIn ?? DateTime.Today,
                CheckOutDate = checkOut ?? DateTime.Today.AddDays(1)
            };
            if (roomId.HasValue) reservation.RoomId = roomId.Value;
            if (guestId.HasValue) reservation.GuestId = guestId.Value;

            LoadLists(reservation.GuestId, reservation.RoomId);
            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Reservation reservation)
        {
            // The server decides these values, not the form
            reservation.Status = "Confirmed";
            reservation.PaymentStatus = "Unpaid";
            reservation.CreatedAt = DateTime.Now;
            ModelState.Remove("Status");
            ModelState.Remove("PaymentStatus");

            if (reservation.CheckInDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("CheckInDate", "Check-in date cannot be in the past.");
            }

            var room = _context.Rooms.Include(r => r.RoomType).FirstOrDefault(r => r.RoomId == reservation.RoomId);
            if (room == null)
            {
                ModelState.AddModelError("RoomId", "Selected room was not found.");
            }
            else
            {
                ValidateRoomRules(reservation, room, null);
            }

            if (!ModelState.IsValid)
            {
                LoadLists(reservation.GuestId, reservation.RoomId);
                return View(reservation);
            }

            // Billing: total = number of nights x room rate per night
            reservation.TotalCost = reservation.Nights * room!.RoomType!.RatePerNight;

            _context.Reservations.Add(reservation);
            _context.SaveChanges();
            TempData["Success"] = "Reservation created. Total cost: PHP " + reservation.TotalCost.ToString("N2");
            return RedirectToAction("Details", new { id = reservation.ReservationId });
        }

        // ------------------------------------------------------------
        // UPDATE (only while the reservation is still Confirmed)
        // ------------------------------------------------------------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();

            if (reservation.Status != "Confirmed")
            {
                TempData["Error"] = "Only Confirmed reservations can be edited.";
                return RedirectToAction("Index");
            }

            LoadLists(reservation.GuestId, reservation.RoomId);
            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Reservation reservation)
        {
            if (id != reservation.ReservationId) return NotFound();

            var existing = _context.Reservations.Include(r => r.Payments)
                                   .FirstOrDefault(r => r.ReservationId == id);
            if (existing == null) return NotFound();

            if (existing.Status != "Confirmed")
            {
                TempData["Error"] = "Only Confirmed reservations can be edited.";
                return RedirectToAction("Index");
            }

            ModelState.Remove("Status");
            ModelState.Remove("PaymentStatus");

            var room = _context.Rooms.Include(r => r.RoomType).FirstOrDefault(r => r.RoomId == reservation.RoomId);
            if (room == null)
            {
                ModelState.AddModelError("RoomId", "Selected room was not found.");
            }
            else
            {
                ValidateRoomRules(reservation, room, id);
            }

            if (!ModelState.IsValid)
            {
                LoadLists(reservation.GuestId, reservation.RoomId);
                return View(reservation);
            }

            // Copy the editable fields, then recompute billing
            existing.GuestId = reservation.GuestId;
            existing.RoomId = reservation.RoomId;
            existing.CheckInDate = reservation.CheckInDate;
            existing.CheckOutDate = reservation.CheckOutDate;
            existing.NumberOfGuests = reservation.NumberOfGuests;
            existing.TotalCost = existing.Nights * room!.RoomType!.RatePerNight;
            existing.PaymentStatus = GetPaymentStatus(existing.TotalCost, existing.Payments.Sum(p => p.Amount));

            _context.SaveChanges();
            TempData["Success"] = "Reservation updated.";
            return RedirectToAction("Details", new { id = existing.ReservationId });
        }

        // ------------------------------------------------------------
        // CANCEL (this is how a reservation is "deleted")
        // ------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();

            if (reservation.Status != "Confirmed")
            {
                TempData["Error"] = "Only Confirmed reservations can be cancelled.";
                return RedirectToAction("Index");
            }

            reservation.Status = "Cancelled";
            _context.SaveChanges();
            TempData["Success"] = "Reservation cancelled.";
            return RedirectToAction("Index");
        }

        // ------------------------------------------------------------
        // CHECK-IN / CHECK-OUT
        // ------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckIn(int id)
        {
            var reservation = _context.Reservations.Include(r => r.Room).FirstOrDefault(r => r.ReservationId == id);
            if (reservation == null) return NotFound();

            if (reservation.Status != "Confirmed")
            {
                TempData["Error"] = "Only Confirmed reservations can be checked in.";
            }
            else if (reservation.CheckInDate.Date > DateTime.Today)
            {
                TempData["Error"] = "Guest cannot check in before the check-in date.";
            }
            else if (reservation.Room!.Status == "Maintenance")
            {
                TempData["Error"] = "The room is under maintenance.";
            }
            else
            {
                reservation.Status = "CheckedIn";
                reservation.Room.Status = "Occupied";
                _context.SaveChanges();
                TempData["Success"] = "Guest checked in to room " + reservation.Room.RoomNumber + ".";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CheckOut(int id)
        {
            var reservation = _context.Reservations.Include(r => r.Room).FirstOrDefault(r => r.ReservationId == id);
            if (reservation == null) return NotFound();

            if (reservation.Status != "CheckedIn")
            {
                TempData["Error"] = "Only guests who are checked in can check out.";
            }
            else if (reservation.PaymentStatus != "Paid")
            {
                TempData["Error"] = "The bill must be fully paid before check-out.";
            }
            else
            {
                reservation.Status = "CheckedOut";
                reservation.Room!.Status = "Available";
                _context.SaveChanges();
                TempData["Success"] = "Guest checked out. Room " + reservation.Room.RoomNumber + " is now available.";
            }
            return RedirectToAction("Index");
        }

        // ------------------------------------------------------------
        // HELPER METHODS
        // ------------------------------------------------------------

        // Overlap rule: two bookings overlap when
        //   existing.CheckIn < new.CheckOut  AND  existing.CheckOut > new.CheckIn
        // Cancelled reservations are ignored.
        private bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut, int? ignoreReservationId)
        {
            DateTime start = checkIn.Date;
            DateTime end = checkOut.Date;

            bool hasOverlap = _context.Reservations.Any(r =>
                r.RoomId == roomId
                && r.Status != "Cancelled"
                && r.ReservationId != (ignoreReservationId ?? 0)
                && r.CheckInDate < end
                && r.CheckOutDate > start);

            return !hasOverlap;
        }

        // Checks that apply to both Create and Edit
        private void ValidateRoomRules(Reservation reservation, Room room, int? ignoreReservationId)
        {
            if (room.Status == "Maintenance")
            {
                ModelState.AddModelError("RoomId", "This room is under maintenance and cannot be reserved.");
            }

            if (room.RoomType != null && reservation.NumberOfGuests > room.RoomType.Capacity)
            {
                ModelState.AddModelError("NumberOfGuests",
                    "This room type holds at most " + room.RoomType.Capacity + " guests.");
            }

            if (reservation.CheckOutDate.Date > reservation.CheckInDate.Date
                && !IsRoomAvailable(room.RoomId, reservation.CheckInDate, reservation.CheckOutDate, ignoreReservationId))
            {
                ModelState.AddModelError("RoomId", "This room is already booked for the selected dates.");
            }
        }

        private static string GetPaymentStatus(decimal total, decimal paid)
        {
            if (paid <= 0) return "Unpaid";
            if (paid < total) return "Partial";
            return "Paid";
        }

        // Fills the Guest and Room drop-down lists
        private void LoadLists(int selectedGuest, int selectedRoom)
        {
            var guests = _context.Guests.OrderBy(g => g.LastName).ToList();
            ViewBag.Guests = new SelectList(guests, "GuestId", "FullName", selectedGuest);

            var rooms = _context.Rooms.Include(r => r.RoomType).OrderBy(r => r.RoomNumber).ToList()
                .Select(r => new
                {
                    r.RoomId,
                    Label = r.RoomNumber + " - " + r.RoomType!.Name + " (PHP " + r.RoomType.RatePerNight.ToString("N2") + "/night)"
                });
            ViewBag.Rooms = new SelectList(rooms, "RoomId", "Label", selectedRoom);
        }
    }
}
