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
        #region Index&Details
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
        #endregion

        #region Create

        public IActionResult Create() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (!result)
            {


                ModelState.AddModelError("", "Cannot create member");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created Successfuly";
            return RedirectToAction(nameof(Index));//prg

        }

        #endregion


        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemebrToUpdate(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member cant be edited";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Cannot Modified the member");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";

            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region Delete
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct) {

            var member = await _memberService.GetMemberDetailsAsync(id,ct);
            if (member is null) {
                TempData["Error message"] = "Cannot be deleted";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute]int id,CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (!result)
                TempData["ErrorMessage"] = "Failed to delete member";
            else
                TempData["SuccessMessage"] = "Succefully Deleted Member";
           return RedirectToAction(nameof(Index));



        }

        #endregion


    }
}
