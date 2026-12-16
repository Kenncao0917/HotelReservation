using HotelReservation.Models;

namespace HotelReservation.ViewModels
{
    public class AvailabilityViewModel
    {
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public int? RoomTypeId { get; set; }
        public bool Searched { get; set; }
        public List<Room> AvailableRooms { get; set; } = new List<Room>();
    }
}
