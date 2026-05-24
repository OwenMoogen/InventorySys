using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Services;
using SMSv1.ViewModels;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin},{RoleConstant.Office},{RoleConstant.Outlet}")]
    public class CheckerMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly ICheckerService _checkerService;

        public CheckerMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, ICheckerService checkerService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("StaffMgmController");
            _checkerService = checkerService;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var ret = await _checkerService.GetAllChecker(user.BranchUUID ?? string.Empty);

            if (ret == null || ret.ResponseCode != APIResponseCode.SUCCESS)
                SetTempDataController(ret.ResponseCode, ret.ResponseMsg);

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(ret);
        }

        [HttpPost]
        public async Task<IActionResult> Add(string staffList)
        {
            var user = await _userManager.GetUserAsync(User);

            // Call services 
            var ret = await _checkerService.AddChecker(staffList, user);

            if (ret != null && ret.ResponseCode == "SUCCESS")
            {
                return RedirectToAction("UpdateChecker", new { batchNo = ret.batchNo });
            }
            else
            {
                SetTempDataController(ret.ResponseCode, ret.ResponseMsg);
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> UpdateChecker(string batchNo, bool isUploadPrevious = false)
        {
            if (isUploadPrevious && TempData["UpdateStockScanned"] != null)
            {
                var updateStockScannedJson = TempData["UpdateStockScanned"].ToString();

                var updateStockScanned = JsonConvert.DeserializeObject<UpdateStockScanned>(updateStockScannedJson); // Deserialize it

                //Call services with batchNo
                var ret = await _checkerService.GetChecker(updateStockScanned);

                if (ret != null && ret.ResponseCode == "SUCCESS")
                {
                    SetTempDataController(ret.ResponseCode, ret.ResponseMsg);

                    ResetTempDataController(new ActionMessageHandler()
                    {
                        ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                        AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                        Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
                    });

                    return View(ret);
                }
                else
                {
                    SetTempDataController(ret.ResponseCode, ret.ResponseMsg);

                    ResetTempDataController(new ActionMessageHandler()
                    {
                        ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                        AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                        Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
                    });

                    return RedirectToAction("Index");
                }
            }
            else { 
                // Call services with batchNo
                var ret = await _checkerService.GetChecker(batchNo);

                if (ret != null && ret.ResponseCode == "SUCCESS")
                {
                    return View(ret);
                }
                else
                {
                    SetTempDataController(ret.ResponseCode, ret.ResponseMsg);

                    ResetTempDataController(new ActionMessageHandler()
                    {
                        ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                        AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                        Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
                    });

                    return RedirectToAction("Index");
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateChecker(string batchNo, string stockScannedString)
        {
            // After that return to GET view
            var ret = await _checkerService.UpdateChecker(batchNo, stockScannedString);
            // Store the UpdateStockScanned object in TempData
            TempData["UpdateStockScanned"] = JsonConvert.SerializeObject(ret);  // Serialize it

            // Return to View
            return RedirectToAction("UpdateChecker", new { batchNo = ret.batchNo, isUploadPrevious = true});
        }

        [HttpPost]
        public async Task<IActionResult> SubmitChecker(string batchNo)
        {
            var user = await _userManager.GetUserAsync(User);

            // After that return to GET view
            var ret = await _checkerService.SubmitChecker(batchNo, user);

            SetTempDataController(ret.ResponseCode, ret.ResponseMsg);

            // Return to View
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ViewChecker(string batchNo)
        {
            var test = await _checkerService.ViewChecker(batchNo);

            var ret = new UpdateCheckerVM()
            {
                ResponseCode = APIResponseCode.SUCCESS,
                ResponseMsg = APIResponseCode.SUCCESS,
                branchName = "Q-Lap",
                staffList = new List<Staff> { new Staff { staffCode = "LCY", staffName = "LCY" } },
                scannedStock = new List<string> { "MT0001", "MT0002" }
            };

            return View(ret);
        }

        public async Task<IActionResult> VerifyStaff(string staffCode)
        {
            try
            {
                var staff = await _checkerService.VerifyStaffByStaffCode(staffCode);

                return Json(staff);
            }
            catch (Exception ex)
            {
                return Json(new Staff()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                });
            }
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
