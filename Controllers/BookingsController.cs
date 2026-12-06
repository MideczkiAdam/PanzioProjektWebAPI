using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Models;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    public BookingsController(PanzioDbContext context)
    {
        _context = context;
    }

    private bool IsValidStatusTransition(BookingStatus currentStatus, BookingStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        return currentStatus switch
        {
            BookingStatus.Pending => newStatus == BookingStatus.Confirmed || newStatus == BookingStatus.Cancelled,
            BookingStatus.Confirmed => newStatus == BookingStatus.CheckedIn || newStatus == BookingStatus.Cancelled,
            BookingStatus.CheckedIn => newStatus == BookingStatus.CheckedOut,
            BookingStatus.CheckedOut => false,
            BookingStatus.Cancelled => false,
        };
    }

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetBookingDTO>>> GetBooking(
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery] BookingStatus? status,
        [FromQuery] int? guestId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
        )
    {
        if (dateFrom.HasValue && dateTo.HasValue &&
                dateFrom > dateTo)
        {
            return BadRequest("A kezdő dátum nem lehet későbbi a záró dátumnál!");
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

        if (booking.CheckIn >= booking.CheckOut)
        {
            return BadRequest("A bejelentkezés dátuma nem lehet nagyobb vagy egyenlő a kijelentkezés dátumával!");
        }

        var guestExists = await _context.Guests.AnyAsync(g => g.Id == booking.GuestId);

        if (!guestExists)
        {
            return BadRequest($"A(z) {booking.GuestId} azonosítójú vendég nem létezik!");
        }

        var roomType = await _context.RoomTypes.FirstOrDefaultAsync(r => r.Id == booking.RoomTypeId);

        if (roomType == null)
        {
            return BadRequest($"A(z) {booking.RoomTypeId} azonosítójú szoba nem létezik!");
        }

        if (!Enum.IsDefined(typeof(BookingStatus), booking.Status))
        {
            return BadRequest("Érvénytelen foglalási státusz!");
        }

        if (!IsValidStatusTransition(existingBooking.Status, booking.Status))
        {
            return BadRequest($"A foglalás státusza nem változtatható {existingBooking.Status} értékről {booking.Status} értékre!");
        }

        if (booking.Status == BookingStatus.Cancelled && DateTime.Today >= existingBooking.CheckIn)
        {
            return BadRequest("A foglalás lemondása csak az érkezés napja előtt lehetséges.");
        }

        var availableRooms = await _context.Rooms
       .Where(r =>
           r.RoomTypeId == booking.RoomTypeId &&
           r.IsActive &&
           !r.Bookings.Any(b =>
               b.Id != id &&
               b.CheckIn < booking.CheckOut &&
               b.CheckOut > booking.CheckIn &&
               b.Status != BookingStatus.Cancelled
           )
       )
       .ToListAsync();

        if (!availableRooms.Any())
        {
            return BadRequest("Nincs szabad szoba a kiválasztott típusból a megadott időszakban!");
        }

        var random = Random.Shared;
        var selectedRoom = availableRooms[random.Next(availableRooms.Count)];

        existingBooking.GuestId = booking.GuestId;
        existingBooking.RoomId = selectedRoom.Id;
        existingBooking.CheckIn = booking.CheckIn;
        existingBooking.CheckOut = booking.CheckOut;
        existingBooking.NumberOfGuests = booking.NumberOfGuests;
        existingBooking.Status = booking.Status;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Booking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<PostBookingDTO>> PostBooking(PostBookingDTO booking)
    {
        if (booking.CheckIn >= booking.CheckOut)
        {
            return BadRequest("A bejelntkezés dátuma nem lehet nagyobb vagy egyenlő a kijelentkezés dátumával!");
        }

        var guestExists = await _context.Guests.AnyAsync(g => g.Id == booking.GuestId);

        if (!guestExists)
        {
            return BadRequest($"A(z) {booking.GuestId} azonosítójú vendég nem létezik!");
        }

        var roomType = await _context.RoomTypes.FirstOrDefaultAsync(rt => rt.Id == booking.RoomTypeId);

        if (roomType == null)
        {
            return BadRequest($"A(z) {booking.RoomTypeId} azonosítójú szoba nem létezik!");
        }

        if (booking.NumberOfGuests > roomType.Capacity)
        {
            return BadRequest($"A kiválasztott szobatípus maximális kapacitása {roomType.Capacity} fő!");
        }

        var availableRooms = await _context.Rooms
            .Where(r =>
                    r.RoomTypeId == booking.RoomTypeId &&
                    r.IsActive &&
                    !r.Bookings.Any(b =>
                        b.CheckIn < booking.CheckOut &&
                        b.CheckOut > booking.CheckIn &&
                        b.Status != BookingStatus.Cancelled
                    )
            )
            .ToListAsync();

        if (!availableRooms.Any())
        {
            return BadRequest("Nincs szabad szoba a kiválasztott típusból a megadott időszakban!");
        }

        var random = Random.Shared;
        var selectedRoom = availableRooms[random.Next(availableRooms.Count)];

        var nights = (booking.CheckOut - booking.CheckIn).Days;
        var totalPrice = nights * roomType.PricePerNight;

        var newBooking = new Booking
        {
            GuestId = booking.GuestId,
            RoomId = selectedRoom.Id,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = BookingStatus.Pending,
            TotalPrice = totalPrice,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(newBooking);
        await _context.SaveChangesAsync();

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
