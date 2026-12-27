using GymManagementSystem.ViewModels.Bookings;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IBookingService
    {
        Task<SessionAttendanceViewModel?> GetAttendanceAsync(int sessionId, CancellationToken ct = default);

        Task<(bool IsSuccess, string? Error)> BookAsync(int sessionId, int memberId, CancellationToken ct = default);

        Task<(bool IsSuccess, string? Error)> CancelAsync(int bookingId, CancellationToken ct = default);
    }
}
