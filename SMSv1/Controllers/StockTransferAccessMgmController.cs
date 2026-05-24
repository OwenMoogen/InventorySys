using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin}")]
    public class StockTransferAccessMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly IStaffService _staffService;
        private readonly IStockTransferAccessService _stAccessService;

        public StockTransferAccessMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, IStaffService staffService, IStockTransferAccessService stAccessService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("StockTransferAccessController");
            _staffService = staffService;
            _stAccessService = stAccessService;
        }

        public async Task<IActionResult> Index()
        {
            var stockAccessL = await _stAccessService.GetStockTransferAccessStaffListing();
            
            List<StockTransferAccess> stockTransferAccessStaffs = new List<StockTransferAccess>();

            if (stockAccessL.ResponseCode != APIResponseCode.SUCCESS)
                SetTempDataController("FAILURE", "Kindly Contact Admin");
            else
                stockTransferAccessStaffs = stockAccessL.stockTransferAccessList;

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(stockTransferAccessStaffs);
        }

        #region Add
        public async Task<IActionResult> Add()
        {
            var vm = new StockTransferAccessAddModel();
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            List<SelectListItem> selectListItems_StaffList = new List<SelectListItem>();

            var staffL = await _staffService.GetStaff(APIConstant.ALL);

            if (staffL == null || staffL.ResponseCode != APIResponseCode.SUCCESS || staffL.staffs == null)
            {
                SetTempDataController("FAILURE", "Kindly Contact Admin");
                return RedirectToAction("Index");
            }

            if (!userRoles.Contains(RoleConstant.Developer))
                staffL.staffs = staffL.staffs.Where(x => x.developer == false).ToList();

            foreach (var staff in staffL.staffs)
            {
                SelectListItem selectListItem = new SelectListItem();

                selectListItem.Text = staff.staffCode + "  (" + staff.staffName + ")";
                selectListItem.Value = staff.staffCode;

                selectListItems_StaffList.Add(selectListItem);
            }

            vm.staffList = selectListItems_StaffList;

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Add(StockTransferAccessAddModel stockTransferAccessStaff)
        {
            if (!ModelState.IsValid)
            {
                return View(stockTransferAccessStaff);
            }

            var staff = await _staffService.GetStaffByCode(stockTransferAccessStaff.staffCode);
            stockTransferAccessStaff.generatedUUID = staff == null ? "" : staff.generatedUUID;
            
            var response = await _stAccessService.AddStaffStockTransferAccess(stockTransferAccessStaff);

            SetTempDataController(response.ResponseCode, response.ResponseMsg);

            return RedirectToAction("Index");
        }
        #endregion

        //#region Edit
        //public async Task<IActionResult> Edit(string stockTransferAccessGUID)
        //{
        //    var response = await _stAccessService.GetStaffStockTransferAccessByGUID(stockTransferAccessGUID);

        //    if (response != null && response.ResponseCode == "SUCCESS")
        //    {
        //        return View(response);
        //    }
        //    else
        //    {
        //        SetTempDataController(response.ResponseCode, response.ResponseMsg);
        //        return RedirectToAction("Index");
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> Edit(StockTransferAccess stockTransferAccessStaff)
        //{
        //    var user = await _userManager.GetUserAsync(User);

        //    if (!ModelState.IsValid)
        //    {
        //        return View(stockTransferAccessStaff);
        //    }

        //    stockTransferAccessStaff.updatedBy = user.Id;

        //    var response = await _stAccessService.UpdateStaffStockTransferAccess(stockTransferAccessStaff);

        //    SetTempDataController(response.ResponseCode, response.ResponseMsg);

        //    return RedirectToAction("Index");
        //}
        //#endregion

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
