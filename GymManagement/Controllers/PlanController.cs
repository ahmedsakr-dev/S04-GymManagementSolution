using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        //private GymDbContext dbContext = new GymDbContext();
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        #region Index & IndexTest
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //var plans = await dbContext.Plans.ToListAsync();
            var plans = await _planRepository.GetAllAsync(ct);
            var plansViewModels = plans.Select((p) => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return View(plansViewModels);
        }
        #endregion

        #region Edit [Get - Post]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            bool hasCurrentMembershipAsync = await _membershipRepository.AnyAsync((m) => m.Id == id && m.EndDate > m.StartDate, ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            var planViewModel = new UpdatePlanViewModel()
            {
                Description = plan.Description,
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            bool hasCurrentMembershipAsync = await _membershipRepository.AnyAsync((m) => m.Id == id && m.EndDate > m.StartDate, ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
        }
        #endregion
    }
}
