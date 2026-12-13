using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.DTOs;
using PanzioProjektWebAPI.Models;
using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    public RoomsController(PanzioDbContext context)
    {
        _context = context;
    }
    private static readonly Expression<Func<Room, GetRoomDTO>> ToDto = r => new GetRoomDTO
    {
        Id = r.Id,
        Number = r.Number,
        Floor = r.Floor,
        IsActive = r.IsActive,
        RoomTypeId = r.RoomTypeId,
        RoomTypeName = r.RoomType.Name,
        Capacity = r.RoomType.Capacity,
        PricePerNight = r.RoomType.PricePerNight
    };

    private static IQueryable<Room> ApplySort(IQueryable<Room> query, string? sortBy, bool desc)
    {
        switch (sortBy?.ToLower())
        {
            case "floor":
                return desc ? query.OrderByDescending(r => r.Floor).ThenBy(r => r.Number)
                            : query.OrderBy(r => r.Floor).ThenBy(r => r.Number);
            case "capacity":
                return desc ? query.OrderByDescending(r => r.RoomType.Capacity).ThenBy(r => r.Number)
                            : query.OrderBy(r => r.RoomType.Capacity).ThenBy(r => r.Number);
            case "price":
                return desc ? query.OrderByDescending(r => r.RoomType.PricePerNight).ThenBy(r => r.Number)
                            : query.OrderBy(r => r.RoomType.PricePerNight).ThenBy(r => r.Number);
            default:
                return desc ? query.OrderByDescending(r => r.Number)
                            : query.OrderBy(r => r.Number);
        }
    }

    // GET: api/Room
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetRoomDTO>>> GetRooms(
        [FromQuery] int Page = 1,
        [FromQuery] int PageSize = 10,
        [FromQuery] int? Floor = null,
        [FromQuery] string? RoomTypeName = null,
        [FromQuery] bool? IsActive = null,
        [FromQuery] DateTime? CheckIn = null,
        [FromQuery] DateTime? CheckOut = null,
        [FromQuery] int? Guests = null,
        [FromQuery] string? SortBy = null,
        [FromQuery] bool SortDesc = false
        )
    {
        if (Page < 1 || PageSize < 1)
            return BadRequest("Az oldal és az oldalméret értékének legalább 1-nek kell lennie!");

        if ((CheckIn == null) != (CheckOut == null))
        {
            return BadRequest("Szabad szoba kereséséhez az érkezés és a távozás napját is meg kell adni!");
        }

        var query = _context.Rooms.AsNoTracking().AsQueryable();

        if (Floor != null)
            query = query.Where(r => r.Floor == Floor);
        if (RoomTypeName != null)
            query = query.Where(r => r.RoomType.Name.ToLower() == RoomTypeName.ToLower());
        if (IsActive != null)
            query = query.Where(r => r.IsActive == IsActive);
        if (Guests != null)
            query = query.Where(r => r.RoomType.Capacity >= Guests);

        if (CheckIn != null && CheckOut != null)
        {
            var checkIn = CheckIn.Value;
            var checkOut = CheckOut.Value;

            if (checkOut <= checkIn)
            {
                return BadRequest("A távozás napjának az érkezés napja utáni napnak kell lennie!");
            }

            query = query
                .Where(r => r.IsActive)
                .Where(r => !r.Bookings.Any(b =>
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckIn < checkOut &&
                    b.CheckOut > checkIn));
        }

        query = ApplySort(query, SortBy, SortDesc);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((Page - 1) * PageSize)
            .Take(PageSize)
            .Select(ToDto)
            .ToListAsync();

        return new PagedResult<GetRoomDTO>
        {
            Items = items,
            TotalCount = totalCount,
            Page = Page,
            PageSize = PageSize
        };
    }

    // GET: api/Room/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetRoomDTO>> GetRoom(int id)
    {
        var room = await _context.Rooms.Where(r => r.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync();

        if (room == null)
        {
            return NotFound($"A(z) {id} azonosítójú szoba nem létezik!");
        }

        return room;
    }

    // PUT: api/Room/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoom(int? id, PutRoomDTO room)
    {
        if (id != room.Id)
        {
            return BadRequest();
        }
        var existingRoom = await _context.Rooms.FindAsync(id);
        if (existingRoom == null)
        {
            return NotFound($"A(z) {id} azonosítójú szoba nem létezik.");
        }

        if (!await _context.RoomTypes.AnyAsync(rt => rt.Name == room.RoomTypeName))
        {
            return BadRequest($"A(z) {room.RoomTypeName} nevű szobatípus nem létezik!");
        }

        if (await _context.Rooms.AnyAsync(r => r.Number == room.Number && r.Id != id))
        {
            return Conflict($"Már létezik '{room.Number}' számú szoba!");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        if (!room.IsActive && await _context.Bookings.AnyAsync(b =>
                b.RoomId == existingRoom.Id &&
                (b.Status == BookingStatus.Pending ||
                 b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.CheckedIn)))
        {
            return Conflict("A szoba nem inaktiválható, mert függő, megerősített vagy bejelentkezett foglalás tartozik hozzá.");
        }

        existingRoom.Number = room.Number;
        existingRoom.Floor = room.Floor;
        existingRoom.RoomTypeId = (await _context.RoomTypes.FirstAsync(rt => rt.Name == room.RoomTypeName)).Id;
        existingRoom.IsActive = room.IsActive;

        try
        {
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RoomExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Room
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetRoomDTO>> PostRoom(PostRoomDTO room)
    {
        if (!await _context.RoomTypes.AnyAsync(rt => rt.Name == room.RoomTypeName))
        {
            return BadRequest($"A(z) {room.RoomTypeName} nevű szobatípus nem létezik!");
        }

        if (await _context.Rooms.AnyAsync(r => r.Number == room.Number))
        {
            return Conflict($"Már létezik '{room.Number}' számú szoba!");
        }

        var newRoom = new Room
        {
            Number = room.Number,
            Floor = room.Floor,
            RoomTypeId = (await _context.RoomTypes.FirstAsync(rt => rt.Name == room.RoomTypeName)).Id,
            IsActive = room.IsActive
        };
        _context.Rooms.Add(newRoom);
        await _context.SaveChangesAsync();

        var result = await _context.Rooms.AsNoTracking()
                .Where(r => r.Id == newRoom.Id)
                .Select(ToDto)
                .FirstAsync();

        return CreatedAtAction("GetRoom", new { id = newRoom.Id }, result);
    }

    // DELETE: api/Room/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int? id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound($"A(z) {id} azonosítójú szoba nem létezik!");
        }

        if (await _context.Bookings.AnyAsync(b => b.RoomId == id))
        {
            return BadRequest("A szoba nem törölhető, mert tartoznak hozzá foglalások!");
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RoomExists(int? id)
    {
        return _context.Rooms.Any(e => e.Id == id);
    }
}
