using mvcSession3Task.ViewModels.Plans;

namespace mvcSession3Task.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>>GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdateViewModel?>GetPlanToUpdateAsync(int planId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default);
    }
}
