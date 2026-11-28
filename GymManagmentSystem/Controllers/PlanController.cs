using GymManagmentSystem.Contexts;
using GymManagmentSystem.Repositeries;
using GymManagmentSystem.Repsoitories.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;


        //private GymContextDb db=new GymContextDb();
        // private PlanRepository plansRepository = new PlanRepository();
        // private IPlanRepository plansRepository = new PlanRepository();

        public PlanController(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
           
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        

        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            //var plans=await db.Plans.ToListAsync();
            var plans = await _planRepository.GetAllAsync(ct);

            return View(plans);
        }
     
        public IActionResult IndexTest()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit (int id ,CancellationToken ct = default)
        {
            var plan=await _planRepository.GetByIdAsync(id,ct);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be edited because it not active or not founded";
                return RedirectToAction(nameof(Index));
            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId==id && m.EndDate > DateTime.Now,ct);
        
        if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited because it is active membership ";
                return RedirectToAction(nameof(Index));

            }
            return View(plan);
        
        }



    }
}
