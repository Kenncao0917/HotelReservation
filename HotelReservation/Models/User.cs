using System.ComponentModel.DataAnnotations;

namespace HotelReservation.Models
{
    // Staff account used by the Login page. Role is "Manager" or "Receptionist".
    public class User
    {
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Role { get; set; } = "Receptionist";
    }
}
