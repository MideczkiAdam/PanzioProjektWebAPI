using PanzioProjektWebAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace PanzioProjektWebAPI.DTOs
{
    public class GetBookingDTO
    {
        public int Id { get; set; }
        [Required]
        public int GuestId { get; set; }
        public string GuestName { get; set; }
        [Required]
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        [Required]
        public DateTime CheckIn { get; set; }
        [Required]
        public DateTime CheckOut { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A vendégek számának legalább 1-nek kell lennie!")]
        public int NumberOfGuests { get; set; }
        [Required]
        public BookingStatus Status { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Az árnak nem negatív számnak kell lennie!")]
        public int TotalPrice { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
    }

    public class PostBookingDTO
    {
        [Required]
        public int GuestId { get; set; }
        [Required]
        public int RoomId { get; set; }
        [Required]
        public DateTime CheckIn { get; set; }
        [Required]
        public DateTime CheckOut { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A vendégek számának legalább 1-nek kell lennie!")]
        public int NumberOfGuests { get; set; }
    }

    public class PutBookingDTO
    {
        public int Id { get; set; }
        [Required]
        public int GuestId { get; set; }
        [Required]
        public int RoomId { get; set; }
        [Required]
        public DateTime CheckIn { get; set; }
        [Required]
        public DateTime CheckOut { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A vendégek számának legalább 1-nek kell lennie!")]
        public int NumberOfGuests { get; set; }
        [Required]
        public BookingStatus Status { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Az árnak nem negatív számnak kell lennie!")]
        public int TotalPrice { get; set; }
    }
}
