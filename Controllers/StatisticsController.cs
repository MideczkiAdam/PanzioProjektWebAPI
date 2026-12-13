using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.DTOs;
using PanzioProjektWebAPI.Models;

namespace PanzioProjektWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly PanzioDbContext _context;

        public StatisticsController(PanzioDbContext context)
        {
            _context = context;
        }

        // GET: api/Statistics/occupancy?from=2026-12-01&to=2027-01-01
        [HttpGet("occupancy")]
        public async Task<ActionResult<PagedResult<RoomTypeOccupancyDTO>>> GetOccupancy([FromQuery] PeriodQuery q)
        {
            var from = q.From!.Value.Date;
            var to = q.To!.Value.Date;

            if (to <= from)
            {
                return BadRequest("A záró dátumnak a kezdő dátum utáni napnak kell lennie.");
            }

            var periodDays = (to - from).Days;

            var totalCount = await _context.RoomTypes.CountAsync();

            var roomTypes = await _context.RoomTypes.AsNoTracking()
                .OrderBy(rt => rt.Name)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(rt => new
                {
                    rt.Id,
                    rt.Name,
                    ActiveRooms = rt.Rooms.Count(r => r.IsActive)
                })
                .ToListAsync();

            var bookings = await _context.Bookings.AsNoTracking()
                .Where(b => b.Status != BookingStatus.Cancelled &&
                            b.CheckIn < to && b.CheckOut > from)
                .Select(b => new { b.Room.RoomTypeId, b.CheckIn, b.CheckOut })
                .ToListAsync();

            var items = roomTypes.Select(rt => new RoomTypeOccupancyDTO
            {
                RoomTypeId = rt.Id,
                RoomTypeName = rt.Name,
                ActiveRooms = rt.ActiveRooms,
                AvailableNights = rt.ActiveRooms * periodDays,
                BookedNights = bookings
                    .Where(b => b.RoomTypeId == rt.Id)
                    .Sum(b =>
                    {
                        var start = b.CheckIn > from ? b.CheckIn : from;
                        var end = b.CheckOut < to ? b.CheckOut : to;
                        return (end - start).Days;
                    })
            }).ToList();

            return new PagedResult<RoomTypeOccupancyDTO>
            {
                TotalCount = totalCount,
                Page = q.Page,
                PageSize = q.PageSize,
                Items = items
            };
        }

        // GET: api/Statistics/revenue?from=2026-10-01&to=2027-01-01
        [HttpGet("revenue")]
        public async Task<ActionResult<PagedResult<RevenueDTO>>> GetRevenue([FromQuery] OptionalPeriodQuery q)
        {
            if (q.From != null && q.To != null && q.To <= q.From)
            {
                return BadRequest("A záró dátumnak a kezdő dátum utáni napnak kell lennie.");
            }

            var query = _context.Bookings.AsNoTracking()
                .Where(b => b.Status != BookingStatus.Pending && b.Status != BookingStatus.Cancelled);

            if (q.From != null)
                query = query.Where(b => b.CheckIn >= q.From.Value);
            if (q.To != null)
                query = query.Where(b => b.CheckIn < q.To.Value);

            var totalCount = await query
                .GroupBy(b => new { b.CheckIn.Year, b.CheckIn.Month })
                .Distinct()
                .CountAsync();

            var items = await query
                .GroupBy(b => new { b.CheckIn.Year, b.CheckIn.Month })
                .Select(g => new RevenueDTO
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalPrice)
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync();

            return new PagedResult<RevenueDTO>
            {
                TotalCount = totalCount,
                Page = q.Page,
                PageSize = q.PageSize,
                Items = items
            };
        }

        // GET: api/Statistics/room-ratings
        [HttpGet("room-ratings")]
        public async Task<ActionResult<PagedResult<RoomRatingDTO>>> GetRoomRatings([FromQuery] PagingQuery q)
        {
            var totalCount = await _context.Rooms.CountAsync();

            var items = await _context.Rooms.AsNoTracking()
                .OrderBy(r => r.Number)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(r => new RoomRatingDTO
                {
                    RoomId = r.Id,
                    RoomNumber = r.Number,
                    RoomTypeName = r.RoomType.Name,
                    ReviewCount = r.Bookings.Count(b => b.Review != null),
                    AverageRating = r.Bookings
                        .Where(b => b.Review != null)
                        .Average(b => (double?)b.Review!.Rating)
                })
                .ToListAsync();

            return new PagedResult<RoomRatingDTO>
            {
                Items = items,
                TotalCount = totalCount,
                Page = q.Page,
                PageSize = q.PageSize
            };
        }

        // GET: api/Statistics/top-guests?page=1&pageSize=5&from=2026-01-01&to=2027-01-01
        [HttpGet("top-guests")]
        public async Task<ActionResult<PagedResult<TopGuestDTO>>> GetTopGuests([FromQuery] OptionalPeriodQuery q)
        {
            if (q.From != null && q.To != null && q.To.Value.Date <= q.From.Value.Date)
            {
                return BadRequest("A záró dátumnak a kezdő dátum utáni napnak kell lennie.");
            }

            var query = _context.Bookings.AsNoTracking()
                .Where(b => b.Status != BookingStatus.Cancelled);

            if (q.From != null)
                query = query.Where(b => b.CheckIn >= q.From.Value.Date);
            if (q.To != null)
                query = query.Where(b => b.CheckIn < q.To.Value.Date);

            var totalCount = await query.Select(b => b.GuestId).Distinct().CountAsync();

            var items = await query
                .GroupBy(b => new { b.GuestId, b.Guest.Name, b.Guest.Email })
                .Select(g => new TopGuestDTO
                {
                    GuestId = g.Key.GuestId,
                    Name = g.Key.Name,
                    Email = g.Key.Email,
                    BookingCount = g.Count(),
                    TotalSpent = g.Sum(b => (double)b.TotalPrice)
                })
                .OrderByDescending(x => x.BookingCount)
                .ThenByDescending(x => x.TotalSpent)
                .ThenBy(x => x.Name)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync();

            return new PagedResult<TopGuestDTO>
            {
                Items = items,
                TotalCount = totalCount,
                Page = q.Page,
                PageSize = q.PageSize
            };
        }
    }
}
