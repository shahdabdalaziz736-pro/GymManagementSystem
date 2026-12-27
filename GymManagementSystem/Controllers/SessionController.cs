using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Bookings;
using GymManagementSystem.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly IBookingService _bookingService;

        public SessionController(ISessionService sessionService, IBookingService bookingService)
        {
            _sessionService = sessionService;
            _bookingService = bookingService;
        }

        private async Task PopulateTrainersAsync(CancellationToken ct, int? selectedTrainerId = null)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _sessionService.GetAllSessionsAsync(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            var attendance = await _bookingService.GetAttendanceAsync(id, ct);

            if (session is null || attendance is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(new SessionDetailsViewModel { Session = session, Attendance = attendance });
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateTrainersAsync(ct);

            var start = DateTime.Now.AddHours(1);
            start = new DateTime(start.Year, start.Month, start.Day, start.Hour, 0, 0);

            return View(new CreateSessionViewModel
            {
                Capacity = 10,
                StartDate = start,
                EndDate = start.AddHours(1)
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersAsync(ct, model.TrainerId);
                return View(model);
            }

            var (isSuccess, error) = await _sessionService.CreateSessionAsync(model, ct);

            if (!isSuccess)
            {
                ModelState.AddModelError("", error ?? "Failed to create the session");
                await PopulateTrainersAsync(ct, model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session Scheduled Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found, or it already started so it can't be edited";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersAsync(ct, session.TrainerId);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersAsync(ct, model.TrainerId);
                return View(model);
            }

            var (isSuccess, error) = await _sessionService.UpdateSessionAsync(id, model, ct);

            if (!isSuccess)
            {
                ModelState.AddModelError("", error ?? "Failed to update the session");
                await PopulateTrainersAsync(ct, model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "An ongoing session can't be deleted";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var (isSuccess, error) = await _sessionService.DeleteSessionAsync(id, ct);

            if (isSuccess)
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            else
                TempData["ErrorMessage"] = error ?? "Failed to delete the session";

            return RedirectToAction(nameof(Index));
        }
    }
}
