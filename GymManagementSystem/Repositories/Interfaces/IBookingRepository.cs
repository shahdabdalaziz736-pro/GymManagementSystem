using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public enum BookingOutcome
    {
        Success,
        SessionNotFound,
        BookingNotFound,
        SessionStarted,
        SessionFull,
        AlreadyBooked,
        Busy
    }

    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetSessionBookingsAsync(int sessionId, CancellationToken ct = default);

        Task<BookingOutcome> TryBookAsync(int sessionId, int memberId, CancellationToken ct = default);

        Task<BookingOutcome> TryCancelAsync(int bookingId, CancellationToken ct = default);
    }
}
