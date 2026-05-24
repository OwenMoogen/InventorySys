using Microsoft.AspNetCore.Mvc;
using SMSv1.Models;
using SMSv1.Services;
using SMSv1.Constant;
using Microsoft.AspNetCore.Identity;
using SMSv1.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;


namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin}")]
    public class BranchMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IBranchService _branchService;

        public BranchMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IBranchService branchService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("BranchMgmController");
            _branchService = branchService;
        }

        #region Index
        public async Task<IActionResult> Index()
        {
            var branchL = await _branchService.GetBranch(APIConstant.ALL);

            if (branchL.ResponseCode != APIResponseCode.SUCCESS)
            {
                SetTempDataController(branchL.ResponseCode, branchL.ResponseMsg);
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(branchL);
        }
        #endregion

        #region Add
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(BranchBE branch)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(branch);
            }

            branch.createdBy = user.Id;

            var response = await _branchService.AddBranch(branch);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(string branchGUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var response = await _branchService.GetBranchByGUID(branchGUID);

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
        public async Task<IActionResult> Edit(BranchBE branch)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(branch);
            }

            branch.modifiedBy = user.Id;

            var response = await _branchService.UpdateBranch(branch);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        #region Private Function
        private void SetTempDataController(string? ResponseCode, string? ResponseMsg)
        {
            APIResponse response = new APIResponse() { 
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
