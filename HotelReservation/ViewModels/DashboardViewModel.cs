namespace HotelReservation.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int ArrivalsToday { get; set; }
        public int DeparturesToday { get; set; }
        public int ActiveReservations { get; set; }
    }
}
