using System.ComponentModel.DataAnnotations;

namespace PanzioProjektWebAPI.DTOs
{
    public class PagingQuery
    {
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }

    public class PeriodQuery : PagingQuery
    {
        [Required]
        public DateTime? From { get; set; }

        [Required]
        public DateTime? To { get; set; }
    }

    public class OptionalPeriodQuery : PagingQuery
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public class RoomTypeOccupancyDTO
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int ActiveRooms { get; set; }
        public int BookedNights { get; set; }
        public int AvailableNights { get; set; }
        public double OccupancyPercent =>
            AvailableNights == 0 ? 0 : Math.Round(100.0 * BookedNights / AvailableNights, 1);
    }

    public class RevenueDTO
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class RoomRatingDTO
    {
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int ReviewCount { get; set; }
        public double? AverageRating { get; set; }
    }

    public class TopGuestDTO
    {
        public int GuestId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public double TotalSpent { get; set; }
    }
}
