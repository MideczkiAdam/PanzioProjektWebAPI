using System.ComponentModel.DataAnnotations;

namespace PanzioProjektWebAPI.DTOs
{
    public class GetReviewDTO
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PostReviewDTO
    {
        [Required]
        public int BookingId { get; set; }
        [Required]
        [Range(1, 5, ErrorMessage = "A minősítésnek 1 és 5 között kell lennie!")]
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }

    public class PutReviewDTO
    {
        public int Id { get; set; }
        [Required]
        [Range(1, 5, ErrorMessage = "A minősítésnek 1 és 5 között kell lennie!")]
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
