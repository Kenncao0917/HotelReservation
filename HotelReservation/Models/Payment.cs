using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelReservation.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int ReservationId { get; set; }

        [Range(1, 10000000, ErrorMessage = "Amount must be greater than 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Display(Name = "Payment Method")]
        [Required(ErrorMessage = "Select a payment method.")]
        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(200)]
        public string? Remarks { get; set; }

        public Reservation? Reservation { get; set; }
    }
}
