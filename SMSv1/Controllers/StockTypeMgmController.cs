using Microsoft.AspNetCore.Mvc;
using SMSv1.Models;
using SMSv1.Repositories;
using SMSv1.Services;
using SMSv1.Constant;
using Microsoft.AspNetCore.Identity;
using SMSv1.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using SMSv1.ViewModels;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office}")]
    public class StockTypeMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IStockTypeService _stockTypeService;

        public StockTypeMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IStockTypeService stockTypeService) {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("StockTypeMgmController");
            _stockTypeService = stockTypeService;
        }

        #region Index
        public async Task<IActionResult> Index()
        {
            var stockTypeL = await _stockTypeService.GetStockType(APIConstant.ALL);
            List<StockType> stockTypes = new List<StockType>();

            if (stockTypeL.ResponseCode != APIResponseCode.SUCCESS)
                SetTempDataController("FAILURE", "Kindly Contact Admin");
            else
                stockTypes = stockTypeL.stockTypes.ToList();

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(stockTypes);
        }
        #endregion

        #region Add
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(StockType stockType)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(stockType);
            }

            stockType.createdBy = user.Id;

            var response = await _stockTypeService.AddStockType(stockType);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(string StockTypeGUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var response = await _stockTypeService.GetStockTypeByGUID(StockTypeGUID);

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
        public async Task<IActionResult> Edit(StockType stockType)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(stockType);
            }

            stockType.modifiedBy = user.Id;

            var response = await _stockTypeService.UpdateStockType(stockType);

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
