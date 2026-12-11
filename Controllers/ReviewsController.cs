using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Models;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly PanzioDbContext _context;
    public ReviewsController(PanzioDbContext context)
    {
        _context = context;
    }

    private static IQueryable<Review> ApplySort(IQueryable<Review> query, string? sortBy, bool desc)
    {
        switch (sortBy?.ToLower())
        {
            case "rating":
                return desc ? query.OrderByDescending(r => r.Rating).ThenBy(r => r.Id)
                            : query.OrderBy(r => r.Rating).ThenBy(r => r.Id);
            case "createdat":
                return desc ? query.OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id)
                            : query.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id);
            default:
                return desc ? query.OrderByDescending(r => r.Id)
                            : query.OrderBy(r => r.Id);
        }
    }

    // GET: api/Review
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetReviewDTO>>> GetReview(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? bookingId = null,
        [FromQuery] int? rating = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDesc = false
        )
    {
        if (page < 1 || pageSize < 1)
            return BadRequest("Az oldal és az oldalméret értékének legalább 1-nek kell lennie!");

        if (rating.HasValue && (rating < 1 || rating > 5))
            return BadRequest("A minősítésnek 1 és 5 között kell lennie!");

        var query = _context.Reviews.AsNoTracking().AsQueryable();

        if (bookingId.HasValue)
            query = query.Where(r => r.BookingId == bookingId.Value);

        if (rating.HasValue)
            query = query.Where(r => r.Rating == rating.Value);

        query = ApplySort(query, sortBy, sortDesc);

        var totalCount = await query.CountAsync();

        var reviews = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new GetReviewDTO
            {
                Id = r.Id,
                BookingId = r.BookingId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        var result = new PagedResult<GetReviewDTO>
        {
            Items = reviews,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return result;
    }

    // GET: api/Review/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GetReviewDTO>> GetReview(int id)
    {
        var review = await _context.Reviews
            .AsNoTracking()
            .Select(r => new GetReviewDTO
            {
                Id = r.Id,
                BookingId = r.BookingId,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null)
        {
            return NotFound();
        }

        return review;
    }

    // PUT: api/Review/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int? id, PutReviewDTO review)
    {
        if (id != review.Id)
        {
            return BadRequest("Az útvonalban és a kérés törzsében megadott értékelésazonosító nem egyezik.");
        }

        var existingReview = await _context.Reviews.FindAsync(id);

        if (existingReview == null)
        {
            return NotFound();
        }

        existingReview.Rating = review.Rating;
        existingReview.Comment = review.Comment;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Review
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<GetReviewDTO>> PostReview(PostReviewDTO review)
    {
        var booking = await _context.Bookings.FindAsync(review.BookingId);

        if (booking == null)
            return BadRequest("A megadott foglalás nem létezik.");

        if (booking.Status != BookingStatus.CheckedOut)
            return BadRequest("Értékelést csak kijelentkezett foglaláshoz lehet rögzíteni.");

        if (await _context.Reviews.AnyAsync(r => r.BookingId == review.BookingId))
            return Conflict("Ehhez a foglaláshoz már tartozik értékelés.");

        var newReview = new Review
        {
            BookingId = review.BookingId,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(newReview);
        await _context.SaveChangesAsync();

        var result = new GetReviewDTO
        {
            Id = newReview.Id,
            BookingId = newReview.BookingId,
            Rating = newReview.Rating,
            Comment = newReview.Comment,
            CreatedAt = newReview.CreatedAt
        };

        return CreatedAtAction(nameof(GetReview), new { id = newReview.Id }, result);
    }

    // DELETE: api/Review/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int? id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
