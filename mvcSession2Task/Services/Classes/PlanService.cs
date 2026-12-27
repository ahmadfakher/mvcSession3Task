using mvcSession3Task.Repositories.Interfaces;
using mvcSession3Task.Services.Interfaces;
using mvcSession3Task.ViewModels.Plans;

namespace mvcSession3Task.Services.Classes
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
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct:ct);

            return plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Description = P.Description,
                IsActive = P.IsActive,
                Name = P.Name,
                DurationDays = P.DurationDays,
                Price = P.Price
            });
        }

        public async Task<UpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;
            if (await HasCurrentMembershipAsync(planId, ct)) return null;

            return new UpdateViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipAsync(planId, ct))) return false;
            
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await HasCurrentMembershipAsync(id, ct)) return false;
            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        #region Helper Methods
        private Task<bool> HasCurrentMembershipAsync(int planId, CancellationToken ct)
        {
            var now = DateTime.Now;
            return _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate >= now, ct);
        }
        #endregion
    }
}
