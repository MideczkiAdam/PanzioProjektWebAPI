using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Models;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
public class GuestsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    public GuestsController(PanzioDbContext context)
    {
        _context = context;
    }

    private static IQueryable<Guest> ApplySort(IQueryable<Guest> query, string? sortBy, bool desc)
    {
        switch (sortBy?.ToLower())
        {
            case "name":
                return desc
                    ? query.OrderByDescending(g => g.Name).ThenBy(g => g.Id)
                    : query.OrderBy(g => g.Name).ThenBy(g => g.Id);

            case "registeredat":
                return desc
                    ? query.OrderByDescending(g => g.RegisteredAt).ThenBy(g => g.Id)
                    : query.OrderBy(g => g.RegisteredAt).ThenBy(g => g.Id);

            default:
                return desc
                    ? query.OrderByDescending(g => g.RegisteredAt).ThenBy(g => g.Id)
                    : query.OrderBy(g => g.RegisteredAt).ThenBy(g => g.Id);
        }
    }

    // GET: api/Guest
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetGuestDTO>>> GetGuest(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDesc = false
        )
    {
        if (page < 1 || pageSize < 1)
            return BadRequest("Az oldal és az oldalméret értékének legalább 1-nek kell lennie!");

        var query = _context.Guests.AsQueryable();
        var totalCount = await query.CountAsync();
        query = ApplySort(query, sortBy, sortDesc);

        var guests = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(g => new GetGuestDTO
            {
                Id = g.Id,
                Name = g.Name,
                Email = g.Email,
                Phone = g.Phone,
                RegisteredAt = g.RegisteredAt
            })
            .ToListAsync();

        var result = new PagedResult<GetGuestDTO>
        {
            Items = guests,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
        return result;
    }

    // GET: api/Guest/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetGuestDTO>> GetGuest(int id)
    {
        var guest = await _context.Guests
            .Where(g => g.Id == id)
            .Select(g => new GetGuestDTO
            {
                Id = g.Id,
                Name = g.Name,
                Email = g.Email,
                Phone = g.Phone,
                RegisteredAt = g.RegisteredAt
            })
            .FirstOrDefaultAsync();

        if (guest == null)
        {
            return NotFound();
        }

        return guest;
    }

    // PUT: api/Guest/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGuest(int? id, PutGuestDTO guest)
    {
        if (id != guest.Id)
        {
            return BadRequest();
        }

        var guestExists = await _context.Guests.FindAsync(id);

        if (guestExists == null)
        {
            return NotFound();
        }

        bool emailExists = await _context.Guests.AnyAsync(g => g.Email == guest.Email && g.Id != id);

        if (emailExists)
        {
            return Conflict("Az email cím már regisztrálva van.");
        }

        guestExists.Name = guest.Name;
        guestExists.Email = guest.Email;
        guestExists.Phone = guest.Phone;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Guest
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetGuestDTO>> PostGuest(PostGuestDTO guest)
    {

        bool emailExists = await _context.Guests.AnyAsync(g => g.Email == guest.Email);

        if (emailExists)
        {
            return Conflict("Az email cím már regisztrálva van.");
        }

        var newGuest = new Guest
        {
            Name = guest.Name,
            Email = guest.Email,
            Phone = guest.Phone,
            RegisteredAt = DateTime.UtcNow
        };
        _context.Guests.Add(newGuest);
        await _context.SaveChangesAsync();

        var result = new GetGuestDTO
        {
            Id = newGuest.Id,
            Name = newGuest.Name,
            Email = newGuest.Email,
            Phone = newGuest.Phone,
            RegisteredAt = newGuest.RegisteredAt
        };

        return CreatedAtAction("GetGuest", new { id = result.Id }, result);
    }

    // DELETE: api/Guest/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGuest(int? id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        bool hasBookings = await _context.Bookings.AnyAsync(b => b.GuestId == id);

        if (hasBookings)
        {
            return BadRequest("A vendégnek vannak foglalásai, nem lehet törölni.");
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
