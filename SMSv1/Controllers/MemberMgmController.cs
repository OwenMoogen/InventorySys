using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office},{RoleConstant.Outlet}")]
    public class MemberMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IMemberService _memberService;

        public MemberMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IMemberService memberService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("MemberMgmController");
            _memberService = memberService;
        }

        #region Index
        public async Task<IActionResult> IndexAsync()
        {
            var memberL = await _memberService.GetMember(APIConstant.ALL);
            List<Member> members = new List<Member>();

            if (memberL == null || memberL.ResponseCode != APIResponseCode.SUCCESS)
            {
                SetTempDataController("FAILURE", "Kindly Contact Admin");
            }
            else
            {
                members = memberL.members;
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(members);
        }
        #endregion

        #region Add
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Member member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }

            var user = await _userManager.GetUserAsync(User);
            member.CreatedBy = user.Id;

            var response = await _memberService.AddMember(member);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        #region Edit
        public async Task<IActionResult> EditAsync(string GeneratedUUID)
        {
            var user = await _userManager.GetUserAsync(User);
            
            var response = await _memberService.GetMemberByGUID(GeneratedUUID);

            if (response != null && response.ResponseCode == "SUCCESS")
            {
                return View(response);
            }
            else
            {
                SetTempDataController(response.ResponseCode, response.ResponseMsg);
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Member member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }

            var user = await _userManager.GetUserAsync(User);
            member.ModifiedBy = user.Id;
            
            var response = await _memberService.UpdateMember(member);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        #region Renew
        public async Task<IActionResult> Renew(string GeneratedUUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var response = await _memberService.GetMemberByGUID(GeneratedUUID);

            if (response != null && response.ResponseCode == "SUCCESS")
            {
                return View(response);
            }
            else
            {
                SetTempDataController(response.ResponseCode, response.ResponseMsg);
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Renew(Member member)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(member);
            }

            member.ModifiedBy = user.Id;

            var response = await _memberService.RenewMember(member);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }

        #endregion

        #region Private Function
        private void SetTempDataController(string? ResponseCode, string? ResponseMsg)
        {
            APIResponse response = new APIResponse()
            {
                ResponseCode = ResponseCode,
                ResponseMsg = ResponseMsg
            };

            var result = ActionMessageProcessor.SetActionMessageProcessor(response);

            TempData["ActionMessageID"] = result.ActionMessageID;
            TempData["AlertType"] = result.AlertType;
            TempData["Message"] = result.Message;
        }

        private void ResetTempDataController(ActionMessageHandler actionMessageHandler)
        {
            var result = ActionMessageProcessor.ResetActionMessageProcessor(actionMessageHandler);

            TempData["ActionMessageID"] = result.ActionMessageID;
            TempData["AlertType"] = result.AlertType;
            TempData["Message"] = result.Message;
        }
        #endregion
    }
}
