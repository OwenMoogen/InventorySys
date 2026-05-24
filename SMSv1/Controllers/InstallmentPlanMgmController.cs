using Microsoft.AspNetCore.Mvc;
using SMSv1.Models;
using SMSv1.Services;
using SMSv1.Constant;
using Microsoft.AspNetCore.Identity;
using SMSv1.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using SMSv1.Enums;


namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office}")]
    public class InstallmentPlanMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IInstallmentPlanService _InstallmentPlanService;

        public InstallmentPlanMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IInstallmentPlanService InstallmentPlanService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("InstallmentPlanMgmController");
            _InstallmentPlanService = InstallmentPlanService;
        }

        public async Task<IActionResult> Index()
        {
            var InstallmentPlanL = await _InstallmentPlanService.GetInstallmentPlan(APIConstant.ALL);

            if (InstallmentPlanL.ResponseCode != APIResponseCode.SUCCESS)
            {
                InstallmentPlanL.installmentList = new List<InstallmentPlan>();
                SetTempDataController("FAILURE", "Kindly Contact Admin");
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(InstallmentPlanL);
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(InstallmentPlan InstallmentPlan)
        {
            var user = await _userManager.GetUserAsync(User);

            InstallmentPlan.createdBy = user.Id;
            InstallmentPlan.status = (int)BranchStatusEnum.Active;

            var response = await _InstallmentPlanService.AddInstallmentPlan(InstallmentPlan);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string InstallmentPlanGUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var response = await _InstallmentPlanService.GetInstallmentPlanByGUID(InstallmentPlanGUID);

            if (response != null)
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
        public async Task<IActionResult> Edit(InstallmentPlan InstallmentPlan)
        {
            var user = await _userManager.GetUserAsync(User);


            InstallmentPlan.modifiedBy = user.Id;

            var response = await _InstallmentPlanService.UpdateInstallmentPlan(InstallmentPlan);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }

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
