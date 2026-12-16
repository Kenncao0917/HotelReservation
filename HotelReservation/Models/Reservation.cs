using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelReservation.Models
{
    // Status values:  Confirmed, CheckedIn, CheckedOut, Cancelled
    // PaymentStatus:  Unpaid, Partial, Paid
    public class Reservation : IValidatableObject
    {
        public int ReservationId { get; set; }

        [Display(Name = "Guest")]
        public int GuestId { get; set; }

        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [Display(Name = "Check-in Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        [Display(Name = "Check-out Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        [Display(Name = "Number of Guests")]
        [Range(1, 20, ErrorMessage = "Number of guests must be between 1 and 20.")]
        public int NumberOfGuests { get; set; } = 1;

        public string Status { get; set; } = "Confirmed";

        [Display(Name = "Total Cost")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalCost { get; set; }

        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; } = "Unpaid";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Guest? Guest { get; set; }
        public Room? Room { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        // Business logic: number of nights = check-out date minus check-in date
        [NotMapped]
        public int Nights => (CheckOutDate.Date - CheckInDate.Date).Days;

        // Custom validation rule (IValidatableObject)
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckOutDate.Date <= CheckInDate.Date)
            {
                yield return new ValidationResult(
                    "Check-out date must be after the check-in date.",
                    new[] { nameof(CheckOutDate) });
            }
        }
    }
}
