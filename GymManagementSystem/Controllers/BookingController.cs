using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> Book(int sessionId, int memberId, CancellationToken ct)
        {
            if (memberId <= 0)
            {
                TempData["ErrorMessage"] = "Please choose a member";
                return RedirectToAction("Details", "Session", new { id = sessionId });
            }

            var (isSuccess, error) = await _bookingService.BookAsync(sessionId, memberId, ct);

            if (isSuccess)
                TempData["SuccessMessage"] = "Member booked successfully";
            else
                TempData["ErrorMessage"] = error ?? "Failed to book the member";

            return RedirectToAction("Details", "Session", new { id = sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, int sessionId, CancellationToken ct)
        {
            var (isSuccess, error) = await _bookingService.CancelAsync(id, ct);

            if (isSuccess)
                TempData["SuccessMessage"] = "Booking cancelled";
            else
                TempData["ErrorMessage"] = error ?? "Failed to cancel the booking";

            return RedirectToAction("Details", "Session", new { id = sessionId });
        }
    }
}
