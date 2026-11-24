using GymManagmentSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymContextDb db=new GymContextDb();

        public async Task<IActionResult> Index()
        {
            var plans=await db.Plans.ToListAsync();
            return View(plans);
        }
     
        public IActionResult IndexTest()
        {
            return View();
        }
    }
}
