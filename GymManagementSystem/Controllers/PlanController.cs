using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);

            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id ,CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id,ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]  int id  , UpdatedPlanViewModel updatedPlan , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }
            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Failed to update this plan");
                return View(updatedPlan);
            }
            TempData["SuccessMessage"] = "The plan is updated successfully";
           return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if(result)
                TempData["SuccessMessage"]= "Plan status changed";
            else TempData["ErrorMessage"]= "Failed to change plan";
            return RedirectToAction(nameof(Index));
        }
    }
}

