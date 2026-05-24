using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;
using SMSv1.Services.Imp;
using SMSv1.ViewModels;

namespace SMSv1.Controllers
{
    public class CampaignMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly ICampaignService _campaignService;

        public CampaignMgmController(UserManager<ApplicationUser> userManager, ICampaignService campaignService)
        {
            _userManager = userManager;
            _campaignService = campaignService;
        }

        public async Task<IActionResult> Index()
        {
            var campaigns = await _campaignService.GetCampaigns(APIConstant.ALL, isRequiredOtherInfo: true);

            if (campaigns.ResponseCode != APIResponseCode.SUCCESS)
                SetTempDataController("FAILURE", "Kindly Contact Admin");


            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(campaigns);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddCampaign campaign)
        {
            if (!ModelState.IsValid)
            {
                return View(campaign);
            }

            var user = await _userManager.GetUserAsync(User);
            campaign.CreatedBy = user.Id;

            var response = await _campaignService.AddCampaign(campaign);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.GetUserAsync(User);

            var response = await _campaignService.GetCampaignByGUID(id);

            return View(response);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Campaign campaign)
        {
            var user = await _userManager.GetUserAsync(User);
            campaign.ModifiedBy = user.Id;

            var response = await _campaignService.UpdateCampaign(campaign);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }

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
