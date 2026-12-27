using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using mvcSession2Task.Contexts;
using mvcSession3Task.Repositories.Interfaces;
using mvcSession3Task.Services.Classes;
using mvcSession3Task.Services.Interfaces;
using mvcSession3Task.ViewModels.Plans;

namespace mvcSession2Task.Controllers
{
    public class PlanController : Controller
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanService _planService;
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository, IPlanService planService)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllPlansAsync(ct);
            return View(plans);
        }

        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
        #endregion
        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateViewModel updatedplan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedplan);
            var result = await _planService.UpdatePlanAsync(id, updatedplan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed to Update");
                return View(updatedplan);
            }
        }
        #endregion
        #endregion
    
        public async Task<IActionResult>ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Change Plan Status";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
