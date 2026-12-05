using GymManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        #endregion

        #region Details
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetailsViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetailsViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetailsViewModel);
        }
        #endregion
    }
}
