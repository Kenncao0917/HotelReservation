using HotelReservation.Data;
using HotelReservation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }

        // READ: all payments, or only the payments of one reservation
        public IActionResult Index(int? reservationId)
        {
            var payments = _context.Payments
                .Include(p => p.Reservation).ThenInclude(r => r!.Guest)
                .AsQueryable();

            if (reservationId.HasValue)
            {
                payments = payments.Where(p => p.ReservationId == reservationId.Value);
            }

            ViewBag.ReservationId = reservationId;
            return View(payments.OrderByDescending(p => p.PaymentDate).ToList());
        }

        // CREATE: record a payment for a reservation
        [HttpGet]
        public IActionResult Create(int reservationId)
        {
            var reservation = LoadReservation(reservationId);
            if (reservation == null) return NotFound();

            return View(new Payment { ReservationId = reservationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Payment payment)
        {
            var reservation = LoadReservation(payment.ReservationId);
            if (reservation == null) return NotFound();

            decimal paid = reservation.Payments.Sum(p => p.Amount);
            decimal balance = reservation.TotalCost - paid;

            if (reservation.Status == "Cancelled")
            {
                ModelState.AddModelError("", "Payments cannot be recorded for a cancelled reservation.");
            }
            if (payment.Amount > balance)
            {
                ModelState.AddModelError("Amount", "Amount is more than the remaining balance (PHP " + balance.ToString("N2") + ").");
            }

            if (!ModelState.IsValid)
            {
                return View(payment);
            }

            payment.PaymentDate = DateTime.Now;
            _context.Payments.Add(payment);

            // Update the payment status of the reservation
            decimal newPaid = paid + payment.Amount;
            if (newPaid >= reservation.TotalCost) reservation.PaymentStatus = "Paid";
            else reservation.PaymentStatus = "Partial";

            _context.SaveChanges();
            TempData["Success"] = "Payment recorded.";
            return RedirectToAction("Details", "Reservations", new { id = reservation.ReservationId });
        }

        // Loads the reservation and puts its billing summary in the ViewBag
        private Reservation? LoadReservation(int reservationId)
        {
            var reservation = _context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Payments)
                .FirstOrDefault(r => r.ReservationId == reservationId);

            if (reservation != null)
            {
                decimal paid = reservation.Payments.Sum(p => p.Amount);
                ViewBag.Reservation = reservation;
                ViewBag.Paid = paid;
                ViewBag.Balance = reservation.TotalCost - paid;
            }
            return reservation;
        }
    }
}
