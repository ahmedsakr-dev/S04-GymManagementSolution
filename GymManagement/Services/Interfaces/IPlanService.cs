using GymManagement.ViewModels.Plans;

namespace GymManagement.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct);
        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct);
    }
}
