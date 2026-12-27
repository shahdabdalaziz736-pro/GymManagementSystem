using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.ViewModels.Bookings
{
    public class BookingViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string MemberEmail { get; set; } = default!;
        public DateTime BookedAt { get; set; }
    }

    public class SessionAttendanceViewModel
    {
        public int SessionId { get; set; }
        public int Capacity { get; set; }
        public int BookedCount { get; set; }
        public int AvailableSpots => Math.Max(0, Capacity - BookedCount);
        public bool IsFull => BookedCount >= Capacity;

        public bool IsOpenForBooking { get; set; }

        public List<BookingViewModel> Bookings { get; set; } = new();

        public List<MemberSelectListViewModel> BookableMembers { get; set; } = new();
    }
}
