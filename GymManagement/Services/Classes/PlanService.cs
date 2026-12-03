using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plans;

namespace GymManagement.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return plans.Select((p) => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive)
                return null;
            if (await HasCurrentMembershipAsync(planId, ct))
                return null;

            return new UpdatePlanViewModel()
            {
                Description = plan.Description,
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
        }

        private async Task<bool> HasCurrentMembershipAsync(int planId, CancellationToken ct) => await _membershipRepository.AnyAsync((m) => m.Id == planId && m.EndDate > m.StartDate, ct);


        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;
            if (await HasCurrentMembershipAsync(id, ct))
                return false;
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipAsync(planId, ct)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;

        }
    }
}
