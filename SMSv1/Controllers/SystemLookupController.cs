using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;
using SMSv1.Services.Imp;

namespace SMSv1.Controllers
{
    public class SystemLookupController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly ISystemLookupService _lookUpService;

        public SystemLookupController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, ISystemLookupService lookUpService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("SystemLookupController");
            _lookUpService = lookUpService;
        }
        public async Task<IActionResult> Index()
        {
            var lookUpL = await _lookUpService.GetAllSystemLookup();

            if (lookUpL.ResponseCode != APIResponseCode.SUCCESS)
            {
                SetTempDataController(lookUpL.ResponseCode, lookUpL.ResponseMsg);
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(lookUpL);
        }

        public IActionResult Add()
        {
            return View();
        }

        public IActionResult Update()
        {
            return View();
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
