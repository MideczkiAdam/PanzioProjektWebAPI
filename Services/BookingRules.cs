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
            if (checkIn.Date >= checkOut.Date)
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
            if (currentStatus == BookingStatus.CheckedOut)
            {
                return "A lezárt foglalás már nem módosítható.";
            }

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

        public int CalculateTotalPrice(decimal pricePerNight, DateTime checkIn, DateTime checkOut)
        {
            var nights = (checkOut.Date - checkIn.Date).Days;
            return (int)(pricePerNight * nights);
        }

        public async Task<(int? RoomId, string? Error)> SelectRoomForUpdate(
            BookingStatus newStatus,
            int currentRoomId,
            int roomTypeId,
            DateTime checkIn,
            DateTime checkOut,
            int bookingId
        )
        {
            var currentRoom = await _context.Rooms
                .FirstOrDefaultAsync(r => r.Id == currentRoomId);

            if (currentRoom == null)
            {
                return (null, "A foglaláshoz rendelt szoba nem található.");
            }

            if (currentRoom.RoomTypeId == roomTypeId)
            {
                if (newStatus == BookingStatus.Cancelled)
                {
                    return (currentRoomId, null);
                }

                var roomIsOccupied = await _context.Bookings.AnyAsync(b =>
                    b.RoomId == currentRoomId &&
                    b.Id != bookingId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckIn < checkOut &&
                    b.CheckOut > checkIn);

                if (roomIsOccupied)
                {
                    return (null, "A foglalás időszaka ütközik egy másik foglalással ebben a szobában.");
                }

                return (currentRoomId, null);
            }

            var (newRoom, error) = await SelectAvailableRoom(
                roomTypeId,
                checkIn,
                checkOut,
                bookingId);

            if (error != null)
            {
                return (null, error);
            }

            if (newRoom == null)
            {
                return (null, "Nincs szabad szoba a kiválasztott típusból a megadott időszakban.");
            }

            return (newRoom.Id, null);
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
