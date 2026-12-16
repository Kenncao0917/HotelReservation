using HotelReservation.Data;
using HotelReservation.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Dashboard: summary numbers for the front desk
        public IActionResult Index()
        {
            DateTime today = DateTime.Today;

            var vm = new DashboardViewModel
            {
                TotalRooms = _context.Rooms.Count(),
                AvailableRooms = _context.Rooms.Count(r => r.Status == "Available"),
                OccupiedRooms = _context.Rooms.Count(r => r.Status == "Occupied"),
                ArrivalsToday = _context.Reservations.Count(r => r.Status == "Confirmed" && r.CheckInDate == today),
                DeparturesToday = _context.Reservations.Count(r => r.Status == "CheckedIn" && r.CheckOutDate == today),
                ActiveReservations = _context.Reservations.Count(r => r.Status == "Confirmed" || r.Status == "CheckedIn")
            };
            return View(vm);
        }

        [AllowAnonymous]
        public IActionResult About()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Contact()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }
    }
}
