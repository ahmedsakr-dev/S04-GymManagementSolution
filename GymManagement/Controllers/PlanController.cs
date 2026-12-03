using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        #region Index & IndexTest
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModels = await _planService.GetAllAsync(ct);
            return View(plansViewModels);
        }
        #endregion

        #region Edit [Get - Post]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var planViewModel = await _planService.GetPlanToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This plan cannot be Edited.";
                return RedirectToAction(nameof(Index));
            }
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);
            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Edited Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Plan failed to be edited.";
                return View(updatedPlan);
            }

        }
        #endregion

        #region Toggle Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int Id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(Id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed ";
            else
                TempData["ErrorMessage"] = "Failed to change plan status.";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
