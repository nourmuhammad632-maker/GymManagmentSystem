using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositeries;
using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.NewFolder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        //private readonly IPlanRepository _planRepository;
        //private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanService _planService;


        //private GymContextDb db=new GymContextDb();
        // private PlanRepository plansRepository = new PlanRepository();
        // private IPlanRepository plansRepository = new PlanRepository();

        public PlanController(IPlanService planService)
        {
           
            
            _planService = planService;
        }

        

        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            //var plans=await db.Plans.ToListAsync();
            var plansViewModels = await _planService.GetALLPlansAsync(ct);
            return View(plansViewModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.TogglActivtionASync(id);
            if (result)
             TempData["SuccessMessage"] = "Plan activity changed";
            
           
            
            else
            
                TempData["ErrorMessage"] = "Failed to change activity";

                  return RedirectToAction(nameof(Index));
            
            

        }


        public IActionResult IndexTest()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit (int id ,CancellationToken ct = default)
        {
            var planToUpdate = await _planService.GetPlanToUpdateAsync(id,ct);
            if (planToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planToUpdate);
        
        }
        [ValidateAntiForgeryToken] //Action filter
        [HttpPost]
        public async Task <IActionResult>Edit([FromRoute] int id,UpdatePlanViewModel Updatedplans,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(Updatedplans);
            }
            var result=await _planService.UpdatePlanASync(id, Updatedplans, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
                    }
            else
            {
                ModelState.AddModelError("", "Plan Cannot be Updated");
                return View(Updatedplans);
            }

         

        }

        


    }
}
