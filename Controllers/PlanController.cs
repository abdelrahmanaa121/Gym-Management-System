using Gym_Management_System.DbContexts;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        //private GymDbContexts db = new(); well be done by Repo
        public PlanController(IplanRepository planRepository, IMemberShipRepository memberShipRepository)
                {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        //public IActionResult IndexTest()
        //{
        //    return View();
        //}
        public async Task<IActionResult>Index()
        {
            //var plans = await db.Plans.ToListAsync();
            //return View(plans);
            //var plans = _planRepository.GetAllAsync();
            //return View(plans);
            var plans = await _planRepository.GetAllAsync();
            //manual mapping
            var planviewmodel = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,
                PlanName = p.Name
            });
            return View(planviewmodel);
        }
        #region Edit
        #region GET
        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetPlanByIDAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberShipAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
            if (hasCurrentMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can't be edited";
                return RedirectToAction(nameof(Index));
            }
            //Model
            var viewmodel = new UpdateViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(viewmodel);
        }

        #endregion
        #region POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateViewModel updatedplan,CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedplan);
            }
            var plan = await _planRepository.GetPlanByIDAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMemberShipAsync = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
            if (hasCurrentMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plan Can't be edited";
                return RedirectToAction(nameof(Index));
            }
            //modifaction
            plan.Description = updatedplan.Description;
            plan.Price = updatedplan.Price;
            plan.DurationDays = updatedplan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(cancellationToken) > 0;
            if (result)
            {
                TempData["SucessMessage"] = "Plan Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan field to update");
                return View(updatedplan);
            }
        }
        #endregion
        #endregion
    }
}
