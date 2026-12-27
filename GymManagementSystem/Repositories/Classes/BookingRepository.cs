using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        private const int MaxAttempts = 5;

        public BookingRepository(GymDbContext dbContext, ILogger<GenericRepository<Booking>> logger)
            : base(dbContext, logger)
        {
        }

        public async Task<IEnumerable<Booking>> GetSessionBookingsAsync(int sessionId, CancellationToken ct = default)
        {
            return await _dbContext.Bookings
                .AsNoTracking()
                .Include(B => B.Member)
                .Where(B => B.SessionId == sessionId)
                .OrderBy(B => B.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<BookingOutcome> TryBookAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                var session = await _dbContext.Sessions.FirstOrDefaultAsync(S => S.Id == sessionId, ct);

                if (session is null)
                    return BookingOutcome.SessionNotFound;

                if (session.StartDate <= DateTime.Now)
                    return BookingOutcome.SessionStarted;

                if (session.BookedCount >= session.Capacity)
                    return BookingOutcome.SessionFull;

                session.BookedCount++;
                session.UpdatedAt = DateTime.Now;

                _dbContext.Bookings.Add(new Booking
                {
                    SessionId = sessionId,
                    MemberId = memberId,
                    CreatedAt = DateTime.Now
                });

                try
                {
                    await _dbContext.SaveChangesAsync(ct);
                    return BookingOutcome.Success;
                }
                catch (DbUpdateConcurrencyException)
                {
                    _dbContext.ChangeTracker.Clear();
                    _logger.LogInformation("Booking concurrency conflict on session {SessionId} (attempt {Attempt})", sessionId, attempt);
                }
                catch (DbUpdateException ex) when (IsUniqueViolation(ex))
                {
                    _dbContext.ChangeTracker.Clear();
                    return BookingOutcome.AlreadyBooked;
                }
                catch (DbUpdateException ex) when (IsCheckViolation(ex))
                {
                    _dbContext.ChangeTracker.Clear();
                    return BookingOutcome.SessionFull;
                }
            }

            _logger.LogWarning("Booking gave up after {Attempts} attempts on session {SessionId}", MaxAttempts, sessionId);
            return BookingOutcome.Busy;
        }

        public async Task<BookingOutcome> TryCancelAsync(int bookingId, CancellationToken ct = default)
        {
            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                var booking = await _dbContext.Bookings
                    .Include(B => B.Session)
                    .FirstOrDefaultAsync(B => B.Id == bookingId, ct);

                if (booking is null)
                    return BookingOutcome.BookingNotFound;

                var session = booking.Session;

                if (session.StartDate <= DateTime.Now)
                    return BookingOutcome.SessionStarted;

                if (session.BookedCount > 0)
                    session.BookedCount--;

                session.UpdatedAt = DateTime.Now;
                _dbContext.Bookings.Remove(booking);

                try
                {
                    await _dbContext.SaveChangesAsync(ct);
                    return BookingOutcome.Success;
                }
                catch (DbUpdateConcurrencyException)
                {
                    _dbContext.ChangeTracker.Clear();
                    _logger.LogInformation("Cancel-booking concurrency conflict on booking {BookingId} (attempt {Attempt})", bookingId, attempt);
                }
            }

            return BookingOutcome.Busy;
        }

        private static bool IsUniqueViolation(DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 2601 or 2627 };

        private static bool IsCheckViolation(DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 547 };
    }
}
