using GymManagementSystem.ViewModels.Bookings;
using System.Globalization;

namespace GymManagementSystem.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }

        public string Description { get; set; } = default!;

        public string TrainerName { get; set; } = default!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Capacity { get; set; }

        public int BookedCount { get; set; }

        public int AvailableSpots => Math.Max(0, Capacity - BookedCount);

        public string Status { get; set; } = default!;

        public TimeSpan Duration => EndDate - StartDate;

        public string TimeRangeDisplay =>
            $"{StartDate.ToString("hh:mm tt", CultureInfo.InvariantCulture)} - {EndDate.ToString("hh:mm tt", CultureInfo.InvariantCulture)}";
    }

    public class SessionDetailsViewModel
    {
        public SessionViewModel Session { get; set; } = default!;
        public SessionAttendanceViewModel Attendance { get; set; } = default!;
    }
}
