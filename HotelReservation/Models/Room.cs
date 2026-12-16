using System.ComponentModel.DataAnnotations;

namespace HotelReservation.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        [Display(Name = "Room Number")]
        [Required(ErrorMessage = "Room number is required.")]
        [StringLength(10)]
        public string RoomNumber { get; set; } = string.Empty;

        [Display(Name = "Room Type")]
        public int RoomTypeId { get; set; }

        [Range(1, 50, ErrorMessage = "Floor must be between 1 and 50.")]
        public int Floor { get; set; } = 1;

        // Available, Occupied or Maintenance
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Available";

        public RoomType? RoomType { get; set; }
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
