using Microsoft.EntityFrameworkCore;
using PanzioProjektWebAPI.Data;
using PanzioProjektWebAPI.Models;

namespace PanzioProjektWebAPI.Services
{
    public class BookingRules
    {
        private readonly PanzioDbContext _context;

        public BookingRules(PanzioDbContext context)
        {
            _context = context;
        }

        public string? ValidateDateRange(DateTime? dateFrom, DateTime? dateTo)
        {
            if (dateFrom.HasValue && dateTo.HasValue &&
                dateFrom > dateTo)
            {
                return "A kezdő dátum nem lehet későbbi a záró dátumnál!";
            }
            return null;
        }

        public string? ValidateBookingDates(DateTime checkIn, DateTime checkOut)
        {
            if (checkIn >= checkOut)
            {
                return "A bejelentkezés dátuma nem lehet nagyobb vagy egyenlő a kijelentkezés dátumával!";
            }

            return null;
        }

        public async Task<string?> ValidateGuestExists(int guestId)
        {
            var guestExists = await _context.Guests.AnyAsync(g => g.Id == guestId);

            if (!guestExists)
            {
                return $"A(z) {guestId} azonosítójú vendég nem létezik!";
            }
            return null;
        }

        public async Task<(RoomType? RoomType, string? Error)> ValidateRoomType(int roomTypeId)
        {
            var roomType = await _context.RoomTypes.FirstOrDefaultAsync(r => r.Id == roomTypeId);

            if (roomType == null)
            {
                return (null, $"A(z) {roomTypeId} azonosítójú szobatípus nem létezik!");
            }
            return (roomType, null);
        }

        public string? ValidateCapacity(int numberOfGuests, int capacity)
        {
            if (numberOfGuests > capacity)
            {
                return $"A kiválasztott szobatípus maximális kapacitása {capacity} fő!";
            }
            return null;
        }

        public string? ValidateStatus(BookingStatus currentStatus, BookingStatus newStatus)
        {
            if (!Enum.IsDefined(newStatus))
            {
                return "Érvénytelen foglalási státusz!";
            }

            if (!IsValidStatusTransition(currentStatus, newStatus))
            {
                return $"A foglalás státusza nem változtatható {currentStatus} értékről {newStatus} értékre!";
            }
            return null;
        }

        public string? ValidateCancellation(BookingStatus newStatus, DateTime checkIn)
        {
            if (newStatus == BookingStatus.Cancelled && DateTime.Today >= checkIn.Date)
            {
                return "A foglalás lemondása csak az érkezés napja előtt lehetséges.";
            }
            return null;
        }

        public async Task<(Room? Room, string? Error)> SelectAvailableRoom(
            int RoomTypeId,
            DateTime CheckIn,
            DateTime CheckOut,
            int? ignoreBookingId = null)
        {
            var availableRooms = await _context.Rooms
                .Where(r =>
                    r.RoomTypeId == RoomTypeId &&
                    r.IsActive &&
                    !r.Bookings.Any(b =>
                        (ignoreBookingId == null || b.Id != ignoreBookingId) &&
                        b.CheckIn < CheckOut &&
                        b.CheckOut > CheckIn &&
                        b.Status != BookingStatus.Cancelled))
                .ToListAsync();

            if (availableRooms.Count == 0)
            {
                return (null, "Nincs szabad szoba a kiválasztott típusból a megadott időszakban!");
            }

            var selectedRoom = availableRooms[Random.Shared.Next(availableRooms.Count)];
            return (selectedRoom, null);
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
                _ => false
            };
        }
    }
}