using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.DTOs;
using PanzioProjektWebAPI.Models;
using PanzioProjektWebAPI.Services;

[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    private readonly BookingRules _bookingRules;
    public BookingsController(PanzioDbContext context, BookingRules bookingRules)
    {
        _context = context;
        _bookingRules = bookingRules;
    }

    private static IQueryable<Booking> ApplySort(IQueryable<Booking> query, string? sortBy, bool desc)
    {
        switch (sortBy?.ToLower())
        {
            case "totalprice":
                return desc
                    ? query.OrderByDescending(b => b.TotalPrice).ThenBy(b => b.Id)
                    : query.OrderBy(b => b.TotalPrice).ThenBy(b => b.Id);

            case "createdat":
                return desc
                    ? query.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id)
                    : query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);

            case "status":
                return desc
                    ? query.OrderByDescending(b => b.Status).ThenBy(b => b.Id)
                    : query.OrderBy(b => b.Status).ThenBy(b => b.Id);

            default:
                return desc
                    ? query.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Id)
                    : query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);
        }
    }

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetBookingDTO>>> GetBooking(
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery] BookingStatus? status,
        [FromQuery] int? guestId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? SortBy = null,
        [FromQuery] bool SortDesc = false
        )
    {
        if (page < 1 || pageSize < 1)
            return BadRequest("Az oldal és az oldalméret értékének legalább 1-nek kell lennie!");

        var dateError = _bookingRules.ValidateDateRange(dateFrom, dateTo);
        if (dateError != null)
        {
            return BadRequest(dateError);
        }

        var query = _context.Bookings.AsQueryable();

        if (dateFrom.HasValue)
        {
            query = query.Where(b =>
                b.CheckOut.Date > dateFrom.Value.Date);
        }

        if (dateTo.HasValue)
        {
            query = query.Where(b =>
                b.CheckIn.Date < dateTo.Value.Date);
        }

        if (status.HasValue)
        {
            query = query.Where(b => b.Status == status.Value);
        }

        if (guestId.HasValue)
        {
            query = query.Where(b => b.GuestId == guestId.Value);
        }

        var totalCount = await query.CountAsync();
        query = ApplySort(query, SortBy, SortDesc);

        var bookings = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new GetBookingDTO
            {
                Id = b.Id,
                GuestId = b.GuestId,
                GuestName = b.Guest.Name,
                RoomId = b.RoomId,
                RoomNumber = b.Room.Number,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                NumberOfGuests = b.NumberOfGuests,
                Status = b.Status,
                TotalPrice = b.TotalPrice,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        var result = new PagedResult<GetBookingDTO>
        {
            Items = bookings,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return result;

    }

    // GET: api/Booking/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetBookingDTO>> GetBooking(int id)
    {
        var booking = await _context.Bookings
            .Where(g => g.Id == id)
            .Select(b => new GetBookingDTO
            {
                Id = b.Id,
                GuestId = b.GuestId,
                GuestName = b.Guest.Name,
                RoomId = b.RoomId,
                RoomNumber = b.Room.Number,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                NumberOfGuests = b.NumberOfGuests,
                Status = b.Status,
                TotalPrice = b.TotalPrice,
                CreatedAt = b.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (booking == null)
        {
            return NotFound();
        }

        return booking;
    }

    // PUT: api/Booking/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutBooking(int? id, PutBookingDTO booking)
    {
        var existingBooking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);

        if (existingBooking == null)
        {
            return NotFound();
        }

        if (id != booking.Id)
        {
            return BadRequest("Az útvonalban és a kérés törzsében megadott foglalásazonosító nem egyezik.");
        }

        var dateError = _bookingRules.ValidateBookingDates(booking.CheckIn, booking.CheckOut);
        if (dateError != null)
        {
            return BadRequest(dateError);
        }

        var guestError = await _bookingRules.ValidateGuestExists(booking.GuestId);

        if (guestError != null)
        {
            return BadRequest(guestError);
        }

        var (roomType, roomTypeError) =
                await _bookingRules.ValidateRoomType(booking.RoomTypeId);

        if (roomTypeError != null)
        {
            return BadRequest(roomTypeError);
        }

        var capacityError = _bookingRules.ValidateCapacity(
                booking.NumberOfGuests,
                roomType!.Capacity);

        if (capacityError != null)
        {
            return BadRequest(capacityError);
        }

        var statusError = _bookingRules.ValidateStatus(
                existingBooking.Status,
                booking.Status);

        if (statusError != null)
        {
            return BadRequest(statusError);
        }

        var cancellationError = _bookingRules.ValidateCancellation(
                booking.Status,
                booking.CheckIn);

        if (cancellationError != null)
        {
            return BadRequest(cancellationError);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var (roomId, roomError) = await _bookingRules.SelectRoomForUpdate(
            booking.Status,
            existingBooking.RoomId,
            booking.RoomTypeId,
            booking.CheckIn,
            booking.CheckOut,
            existingBooking.Id);

        if (roomError != null)
        {
            return BadRequest(roomError);
        }

        existingBooking.GuestId = booking.GuestId;
        existingBooking.RoomId = roomId!.Value;
        existingBooking.CheckIn = booking.CheckIn;
        existingBooking.CheckOut = booking.CheckOut;
        existingBooking.NumberOfGuests = booking.NumberOfGuests;
        existingBooking.Status = booking.Status;

        existingBooking.TotalPrice = _bookingRules.CalculateTotalPrice(
            roomType.PricePerNight,
            booking.CheckIn,
            booking.CheckOut
            );

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return NoContent();
    }

    // POST: api/Booking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetBookingDTO>> PostBooking(PostBookingDTO booking)
    {
        var dateError = _bookingRules.ValidateBookingDates(
                booking.CheckIn,
                booking.CheckOut);

        if (dateError != null)
        {
            return BadRequest(dateError);
        }

        var guestError = await _bookingRules.ValidateGuestExists(booking.GuestId);

        if (guestError != null)
        {
            return BadRequest(guestError);
        }

        var (roomType, roomTypeError) =
                await _bookingRules.ValidateRoomType(booking.RoomTypeId);

        if (roomTypeError != null)
        {
            return BadRequest(roomTypeError);
        }

        var capacityError = _bookingRules.ValidateCapacity(
                booking.NumberOfGuests,
                roomType!.Capacity);

        if (capacityError != null)
        {
            return BadRequest(capacityError);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var (selectedRoom, roomError) =
                await _bookingRules.SelectAvailableRoom(
                    booking.RoomTypeId,
                    booking.CheckIn,
                    booking.CheckOut);

        if (roomError != null)
        {
            return BadRequest(roomError);
        }

        var totalPrice = _bookingRules.CalculateTotalPrice(
            roomType.PricePerNight,
            booking.CheckIn,
            booking.CheckOut
            );

        var newBooking = new Booking
        {
            GuestId = booking.GuestId,
            RoomId = selectedRoom!.Id,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = BookingStatus.Pending,
            TotalPrice = totalPrice,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(newBooking);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var result = await _context.Bookings
                .Where(b => b.Id == newBooking.Id)
                .Select(b => new GetBookingDTO
                {
                    Id = b.Id,
                    GuestId = b.GuestId,
                    GuestName = b.Guest.Name,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.Number,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    NumberOfGuests = b.NumberOfGuests,
                    Status = b.Status,
                    TotalPrice = b.TotalPrice,
                    CreatedAt = b.CreatedAt
                })
                .FirstAsync();

        return CreatedAtAction("GetBooking", new { id = result.Id }, result);
    }

    // DELETE: api/Booking/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int? id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
