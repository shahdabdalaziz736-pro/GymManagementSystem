using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Bookings;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly ISessionRepository _sessionRepo;
        private readonly IMemberRepository _memberRepo;
        private readonly IMembershipRepository _membershipRepo;
        private readonly IMapper _mapper;

        public BookingService(IBookingRepository bookingRepo,
                              ISessionRepository sessionRepo,
                              IMemberRepository memberRepo,
                              IMembershipRepository membershipRepo,
                              IMapper mapper)
        {
            _bookingRepo = bookingRepo;
            _sessionRepo = sessionRepo;
            _memberRepo = memberRepo;
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public async Task<SessionAttendanceViewModel?> GetAttendanceAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == sessionId, false, ct);
            if (session is null)
                return null;

            var bookings = await _bookingRepo.GetSessionBookingsAsync(sessionId, ct);

            var isOpen = session.StartDate > DateTime.Now;

            var attendance = new SessionAttendanceViewModel
            {
                SessionId = session.Id,
                Capacity = session.Capacity,
                BookedCount = session.BookedCount,
                IsOpenForBooking = isOpen,
                Bookings = bookings.Select(B => new BookingViewModel
                {
                    Id = B.Id,
                    MemberId = B.MemberId,
                    MemberName = B.Member.Name,
                    MemberEmail = B.Member.Email,
                    BookedAt = B.CreatedAt
                }).ToList()
            };

            if (isOpen && !attendance.IsFull)
            {
                var members = await _memberRepo.GetBookableMembersAsync(sessionId, session.StartDate, ct);
                attendance.BookableMembers = _mapper.Map<List<MemberSelectListViewModel>>(members);
            }

            return attendance;
        }

        public async Task<(bool IsSuccess, string? Error)> BookAsync(int sessionId, int memberId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.FirstOrDefaultAsync(S => S.Id == sessionId, false, ct);
            if (session is null)
                return (false, "Session not found");

            if (session.StartDate <= DateTime.Now)
                return (false, "This session already started, booking is closed");

            if (!await _memberRepo.AnyAsync(M => M.Id == memberId, ct))
                return (false, "Member not found");

            var hasMembership = await _membershipRepo.AnyAsync(Mb =>
                Mb.MemberId == memberId &&
                Mb.StartDate <= session.StartDate &&
                Mb.EndDate > session.StartDate, ct);

            if (!hasMembership)
                return (false, "This member has no active membership for the session time");

            var outcome = await _bookingRepo.TryBookAsync(sessionId, memberId, ct);

            return outcome switch
            {
                BookingOutcome.Success => (true, null),
                BookingOutcome.SessionFull => (false, "Sorry, the session is full. The last place was just taken"),
                BookingOutcome.AlreadyBooked => (false, "This member is already booked in this session"),
                BookingOutcome.SessionStarted => (false, "This session already started, booking is closed"),
                BookingOutcome.SessionNotFound => (false, "Session not found"),
                BookingOutcome.Busy => (false, "The system is busy right now, please try again"),
                _ => (false, "Failed to book the member")
            };
        }

        public async Task<(bool IsSuccess, string? Error)> CancelAsync(int bookingId, CancellationToken ct = default)
        {
            var outcome = await _bookingRepo.TryCancelAsync(bookingId, ct);

            return outcome switch
            {
                BookingOutcome.Success => (true, null),
                BookingOutcome.BookingNotFound => (false, "Booking not found (maybe it was already cancelled)"),
                BookingOutcome.SessionStarted => (false, "The session already started, the booking can't be cancelled"),
                BookingOutcome.Busy => (false, "The system is busy right now, please try again"),
                _ => (false, "Failed to cancel the booking")
            };
        }
    }
}
