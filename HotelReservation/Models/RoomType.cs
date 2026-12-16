using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelReservation.Models
{
    public class RoomType
    {
        public int RoomTypeId { get; set; }

        [Required(ErrorMessage = "Room type name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Description { get; set; }

        [Display(Name = "Rate per Night")]
        [Range(1, 1000000, ErrorMessage = "Rate must be greater than 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal RatePerNight { get; set; }

        [Range(1, 20, ErrorMessage = "Capacity must be between 1 and 20.")]
        public int Capacity { get; set; } = 2;

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
