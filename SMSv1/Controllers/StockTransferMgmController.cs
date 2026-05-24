using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Models.User;
using SMSv1.Services;
using SMSv1.ViewModels;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office},{RoleConstant.Outlet}")]
    public class StockTransferMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IStaffService _staffService;
        private readonly IStockTransferService _stockTransferService;
        private readonly IStockTransferAccessService _stAccessService;
        private readonly IBranchService _branchService;
        private readonly IStockService _stockService;

        public StockTransferMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IStaffService staffService, IStockTransferService stockTransferService, IStockTransferAccessService stAccessService, IBranchService branchService, IStockService stockService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("StockTransferController");
            _staffService = staffService;
            _stAccessService = stAccessService;
            _stockTransferService = stockTransferService;
            _branchService = branchService;
            _stockService = stockService;
        }

        public async Task<IActionResult> Index()
        {
            // Test
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            var dateFrom = DateTime.Now.AddDays(-90);
            var dateTo = DateTime.Now;

            var apiResult = await _stockTransferService.GetAllStockTransfer(dateFrom, dateTo);

            List<StockTransferItemList> stockTransferVM = new();

            if (apiResult.ResponseCode != APIResponseCode.SUCCESS)
                SetTempDataController(apiResult.ResponseCode, apiResult.ResponseMsg);
            else
            {
                if (userRoles.Contains(RoleConstant.Outlet) && apiResult.stockTransfers.Any())
                    stockTransferVM = apiResult.stockTransfers.Select(x => new StockTransferItemList
                    {
                        // Copy other fields as needed
                        recordNo = x.recordNo,
                        requestType = x.requestType,
                        staffUUID = x.staffUUID,
                        staffCode = x.staffCode,
                        staffName = x.staffName,
                        transferDate = x.transferDate,
                        createdDate = x.createdDate,
                        expiredDate = x.expiredDate,
                        createdBy = x.createdBy,
                        status = x.status,
                        generatedUUID = x.generatedUUID,
                        //modifiedDate = x.modifiedDate,
                        //modifiedBy = x.modifiedBy,
                        //concurrentStamp = x.concurrentStamp,
                        remarks = x.remarks,
                        // etc.
                        //stockList = x.stockList
                        //    .Where(i => i.branchFromUUID == user.BranchUUID)
                        //    .ToList()
                    })
                    //.Where(x => x.stockList.Any()) // Optional: remove those with no matching stockList
                    .ToList();
                else
                    stockTransferVM = apiResult.stockTransfers;
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(stockTransferVM);
        }

        //public async Task<IActionResult> Index()
        //{
        //    // Test
        //    var user = await _userManager.GetUserAsync(User);
        //    var userRoles = await _userManager.GetRolesAsync(user);

        //    var dateFrom = DateTime.Now.AddDays(-90);
        //    var dateTo = DateTime.Now;

        //    var apiResult = await _stockTransferService.GetAllStockTransfer(dateFrom, dateTo);

        //    List<StockTransfer> stockTransferVM = new();

        //    if (apiResult.ResponseCode != APIResponseCode.SUCCESS)
        //        SetTempDataController(apiResult.ResponseCode, apiResult.ResponseMsg);
        //    else
        //    {
        //        if (userRoles.Contains(RoleConstant.Outlet) && apiResult.stockTransfers.Any())
        //            stockTransferVM = apiResult.stockTransfers.Select(x => new StockTransfer
        //            {
        //                // Copy other fields as needed
        //                recordNo = x.recordNo,
        //                requestType = x.requestType,
        //                staffUUID = x.staffUUID,
        //                staffCode = x.staffCode,
        //                staffName = x.staffName,
        //                transferDate = x.transferDate,
        //                createdDate = x.createdDate,
        //                expiredDate = x.expiredDate,
        //                createdBy = x.createdBy,
        //                status = x.status,
        //                generatedUUID = x.generatedUUID,
        //                modifiedDate = x.modifiedDate,
        //                modifiedBy = x.modifiedBy,
        //                concurrentStamp = x.concurrentStamp,
        //                remarks = x.remarks,
        //                // etc.
        //                stockList = x.stockList
        //                    .Where(i => i.branchFromUUID == user.BranchUUID)
        //                    .ToList()
        //            })
        //            .Where(x => x.stockList.Any()) // Optional: remove those with no matching stockList
        //            .ToList();
        //        else
        //            stockTransferVM = apiResult.stockTransfers;
        //    }

        //    ResetTempDataController(new ActionMessageHandler()
        //    {
        //        ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
        //        AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
        //        Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
        //    });

        //    return View(stockTransferVM);
        //}

        #region Edit
        public async Task<IActionResult> ViewTransfer(string stockTransferGUID)
        {
            StockTransfer stockTransferVM = new();

            var apiResult = await _stockTransferService.GetStockTransferByGUID(stockTransferGUID);
            if (apiResult.ResponseCode != APIResponseCode.SUCCESS)
                SetTempDataController(apiResult.ResponseCode, apiResult.ResponseMsg);
            else
            {
                stockTransferVM = apiResult.stockTransfer;
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });


            return View(stockTransferVM);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmTransfer(string generatedUUID, string staffUUID)
        {
            var user = await _userManager.GetUserAsync(User);
            var apiResult = await _stockTransferService.ConfirmStockTransfer(generatedUUID, staffUUID, user.Id);
            
            SetTempDataController(apiResult.ResponseCode, apiResult.ResponseMsg);
            return RedirectToAction("Index", new { isSkipOTP = true });
        }

        [HttpPost]
        public async Task<IActionResult> CancelTransfer(string generatedUUID, string staffUUID)
        {
            var user = await _userManager.GetUserAsync(User);
            var apiResult = await _stockTransferService.CancelStockTransfer(generatedUUID, staffUUID, user.Id);
            
            SetTempDataController(apiResult.ResponseCode, apiResult.ResponseMsg);
            return RedirectToAction("Index", new { isSkipOTP = true });
        }

        #endregion

        #region Add
        public async Task<IActionResult> AddStep1(string? staffCode = null, string? currentBranch = null, string? newBranch = null)
        {
            var vm = new StockTransferAddVM();

            vm.staffList = await _staffService.GetStaffNameDropdown();
            vm.branchList = await _branchService.GetBranchNameDropdown();

            vm.selectedStaffCode = staffCode;
            vm.selectedCurrentBranch = currentBranch;
            vm.selectedNewBranch = newBranch;

            if (!vm.staffList.Any() || !vm.branchList.Any())
            {
                SetTempDataController("FAILURE", "Kindly Contact Admin");
                return RedirectToAction("Index", new { isSkipOTP = true });
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddStep2(StockTransferAddVM model)
        {
            var selectedStaffCode = model.selectedStaffCode;
            var selectedCurrentBranch = model.selectedCurrentBranch;
            var selectedNewBranch = model.selectedNewBranch;
            model.stockList = await _stockService.GetStockNameDropdown(model.selectedCurrentBranch);

            if (string.IsNullOrEmpty(selectedStaffCode) ||
                string.IsNullOrEmpty(selectedCurrentBranch) ||
                string.IsNullOrEmpty(selectedNewBranch))
            {
                ModelState.AddModelError(string.Empty, "All fields must be selected.");
                return View("AddStep1", model);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddStockTransfer(StockTransferAddVM model)
        {
            if (model == null || model.selectedStockUUIDs == null || !model.selectedStockUUIDs.Any())
            {
                SetTempDataController("FAILURE", "Kindly Contact Admin");
                return RedirectToAction("Index", new { isSkipOTP = true });
            }
            var user = await _userManager.GetUserAsync(User);
            var apiResult = await _stockTransferService.AddStockTransfer(model, user.Id);

            SetTempDataController(apiResult.ResponseCode, apiResult.ResponseMsg);
            await Task.Delay(2000);
            return RedirectToAction("Index", new { isSkipOTP = true });
        }
        #endregion

        public async Task<IActionResult> VerifyOtp(string username, string otp)
        {
            var staff = await _staffService.GetStaffByCode(username);

            bool isValid = await _stAccessService.ValidateStaffStockTransferAccess(new StockTransferAccess
            {
                passcode = otp,
                staffCode = username,
                generatedUUID = staff == null ? "" : staff.generatedUUID
            });

            return Json(new { isValid });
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
