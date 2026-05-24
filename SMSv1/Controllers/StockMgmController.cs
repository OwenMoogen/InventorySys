using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office}")]
    public class StockMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IStockService _stockService;
        public StockMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IStockService stockService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("StockMgmController");
            _stockService = stockService;
        }

        #region Index
        public async Task<IActionResult> Index()
        {
            StockList viewModel = await _stockService.GetTotalStockInfoCount();

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(viewModel);
        }
        #endregion

        #region Add
        public async Task<IActionResult> Add()
        {
            var viewModel = await _stockService.PrepareAddStock();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Stock stock)
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (!ModelState.IsValid)
            {
                return View(stock);
            }

            stock.createdBy = user.Id;

            var response = await _stockService.AddStock(stock);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(string StockGUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var viewModel = await _stockService.PrepareEditStock(StockGUID);

            if (viewModel != null && viewModel.ResponseCode == "SUCCESS")
            {
                return View(viewModel);
            }
            else
            {
                SetTempDataController(viewModel.ResponseCode, viewModel.ResponseMsg);
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Stock stock)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return View(stock);
            }
            stock.modifiedBy = user.Id;

            var response = await _stockService.UpdateStock(stock);
            
            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        public async Task<IActionResult> ViewStock(string StockGUID)
        {
            var user = await _userManager.GetUserAsync(User);

            var viewModel = await _stockService.ViewStock(StockGUID);

            if (viewModel != null && viewModel.ResponseCode == "SUCCESS")
            {
                return View(viewModel);
            }
            else
            {
                SetTempDataController(viewModel.ResponseCode, viewModel.ResponseMsg);
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStockList()
        {
            var test = await _stockService.PrepareStockListV2();

            return Json(test);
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
