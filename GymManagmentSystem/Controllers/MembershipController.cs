using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.MemberShipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MembershipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        #region Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipService.GetAllMembershipAsync(ct);
            return View(memberships);

        }
        #endregion

        #region Create


        [HttpGet]

        public async Task<IActionResult> Create(int?memberId,CancellationToken ct)
        {
            await PopulateDropDawnAsync(ct);

            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(CreateMembershipViewModel model,CancellationToken ct)
        {
            //model validation

            if (!ModelState.IsValid)
            {
               await PopulateDropDawnAsync(ct);

                return View(model);
            }
            //call service

            var result = await _memberShipService.CreateMembershipAsync(model, ct);
            //take decesion result validation
            if (!result)
            {
                ModelState.AddModelError("", "Cannot Ctreate Membership");
                return View(model);
            }
            TempData["SuccessMessage"] = "Membership Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct)
        {
            // no validtion
            //call service

            var result=await _memberShipService.CancelMemberShipAsync(id, ct);

            //result validation

            if (!result)
                TempData["ErrorMessage"] = "Membership Failed to cancel";
            else
                TempData["SuccessMessage"] = "Cancellation Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion




        #region private method

        private async Task PopulateDropDawnAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetAllPlansForDropDawnAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetAllMembersForDropDawnAsync(ct), "Id", "Name");
        }
    } 
        #endregion
}
