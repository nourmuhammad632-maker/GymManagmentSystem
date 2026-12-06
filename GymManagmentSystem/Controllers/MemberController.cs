using GymManagmentSystem.Repsoitories.Contract;
using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class MemberController : Controller
    {

        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Failed Not found ";
                return RedirectToAction(nameof(Index));

            }
            return View(memberDetailsToReturn);


        }
    }
}
