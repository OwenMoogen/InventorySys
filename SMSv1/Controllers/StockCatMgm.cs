using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Repositories;
using SMSv1.Services;
using SMSv1.ViewModels;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office}")]
    public class StockCatMgm : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IStockCatService _stockCatService;

        public StockCatMgm(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IStockCatService stockCatService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("StockCatController");
            _stockCatService = stockCatService;
        }

        public async Task<IActionResult> Index()
        {
            var stockCatL = await _stockCatService.GetStockCat(APIConstant.ALL);
            List<StockCat> stockCats = new List<StockCat>();

            if (stockCatL.ResponseCode != APIResponseCode.SUCCESS)
            {
                SetTempDataController("FAILURE", "Kindly Contact Admin");
            }
            else
            {
                stockCats = stockCatL.stockCats;
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(stockCats);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(StockCat stockCat)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(stockCat);
            }

            stockCat.createdBy = user.Id;

            var response = await _stockCatService.AddStockCat(stockCat);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string StockCatGUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var response = await _stockCatService.GetStockCatByGUID(StockCatGUID);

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
        public async Task<IActionResult> Edit(StockCat stockCat)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(stockCat);
            }

            stockCat.modifiedBy = user.Id;

            var response = await _stockCatService.UpdateStockCat(stockCat);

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
