using Microsoft.AspNetCore.Mvc;
using SMSv1.Services;
using Microsoft.AspNetCore.Identity;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Models;
using SMSv1.Enums;
using SMSv1.Models.Transaction;
using SMSv1.DTO;

namespace SMSv1.Controllers
{
    public class BookingMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly ITransactionService _transactionService;
        private readonly IStaffService _staffService;
        private readonly IMemberService _memberService;
        private readonly IStockService _stockService;

        public BookingMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, ITransactionService transactionService, IStaffService staffService, IMemberService memberService, IStockService stockService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("BookingMgmController");
            _transactionService = transactionService;
            _staffService = staffService;
            _memberService = memberService;
            _stockService = stockService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var transList = await _transactionService.GetTransactionMasterList(APIConstant.ALL, TransactionType.Booking, user.BranchUUID);

            if (transList == null || transList.ResponseCode != "SUCCESS")
                SetTempDataController(transList.ResponseCode, transList.ResponseMsg);

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(transList);
        }

        public async Task<IActionResult> Add()
        {
            var user = await _userManager.GetUserAsync(User);

            var addTransaction = await _transactionService.PrepareAddTransaction(user);

            if (addTransaction.ResponseCode != APIResponseCode.SUCCESS)
            {
                SetTempDataController(addTransaction.ResponseCode, addTransaction.ResponseMsg);
                return RedirectToAction("Index");
            }

            return View(addTransaction);
        }

        [HttpPost]
        public async Task<IActionResult> PostAdd(AddTransaction addBooking)
        {
            var user = await _userManager.GetUserAsync(User);
            ModelState.Remove("StockCode");
            ModelState.Remove("PaymentTypeReferencesNo");
            ModelState.Remove("Staff2Code");
            ModelState.Remove("CustomerName");
            ModelState.Remove("CustomerContactNo");
            // Use Manual validation
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            addBooking.CreatedBy = user.Id;

            TransactionMaster booking = await _transactionService.AddTransaction(user, addBooking, TransactionType.Booking);
            SetTempDataController(booking.ResponseCode, booking.ResponseMsg);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ViewBooking(string TransactionUUID)
        {
            // Call to Services
            var viewBooking = await _transactionService.ViewTransaction(TransactionUUID);

            if (viewBooking == null || viewBooking.ResponseCode != "SUCCESS")
            {
                SetTempDataController(viewBooking.ResponseCode, viewBooking.ResponseMsg);
                return RedirectToAction("Index");
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(viewBooking);
        }

        [HttpPost]
        public async Task<IActionResult> AddPayment(AddPayment addPayment)
        {
            var user = await _userManager.GetUserAsync(User);
            //ModelState.Remove("PaymentType");
            //ModelState.Remove("PaymentTypeReferenceNo");
            //if (!ModelState.IsValid)
            //{
            //    return RedirectToAction("ViewBooking", new { TransactionCode = addPayment.BillCode });
            //}

            addPayment.CreatedBy = user.Id;

            var ret = await _transactionService.AddPayment(addPayment);

            SetTempDataController(ret.ResponseCode, ret.ResponseMsg);

            //if (ret == null || ret.ResponseCode != "SUCCESS")
            //{
            //    return RedirectToAction("Index");
            //}

            return RedirectToAction("ViewBooking", new { TransactionUUID = addPayment.TransactionUUID });
        }

        public async Task<IActionResult> CancelBooking(VoidTransactionDto voidTransactionDto)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            // Call to Services
            var ret = await _transactionService.VoidTransaction(user, voidTransactionDto);

            SetTempDataController(ret.ResponseCode, ret.ResponseMsg);


            //if (viewBooking == null || viewBooking.ResponseCode != "SUCCESS")
            //{
            //    SetTempDataController(viewBooking.ResponseCode, viewBooking.ResponseMsg);
            //    return RedirectToAction("Index");
            //}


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

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyStaffCode1(string StaffCode, string Staff2Code)
        {
            return await VerifyStaff(StaffCode, Staff2Code, 1);
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyStaffCode2(string Staff2Code, string StaffCode)
        {
            return await VerifyStaff(StaffCode, Staff2Code, 2);
        }

        public async Task<JsonResult> VerifyStaff(string StaffCode, string Staff2Code, int ValidateStaffModeID) 
        {
            Staff staffInfo = new Staff();
            bool IsStaffInfoValid = false;

            Staff staff2Info = new Staff();
            bool IsStaffInfo2Valid = false;

            if (!string.IsNullOrEmpty(StaffCode))
            {
                staffInfo = await _staffService.GetStaffByCode(StaffCode);
                IsStaffInfoValid = staffInfo != null && staffInfo.ResponseCode == APIResponseCode.SUCCESS ? true : false;
            }

            if (!string.IsNullOrEmpty(Staff2Code))
            {
                staff2Info = await _staffService.GetStaffByCode(Staff2Code);
                IsStaffInfo2Valid = staff2Info != null && staff2Info.ResponseCode == APIResponseCode.SUCCESS ? true : false;
            }

            if (ValidateStaffModeID == 1)
            {
                if (IsStaffInfoValid)
                {
                    if (IsStaffInfo2Valid)
                    {
                        if (staffInfo.staffCode != staff2Info.staffCode)
                        {
                            return Json(true);
                        }
                        else
                        {
                            return Json($"Duplicate with Staff Code 2");
                        }
                    }
                    else
                    {
                        return Json(true);
                    }
                }
            }


            if (ValidateStaffModeID == 2)
            {
                if (IsStaffInfo2Valid)
                {
                    if (IsStaffInfoValid)
                    {
                        if (staffInfo.staffCode != staff2Info.staffCode)
                        {
                            return Json(true);
                        }
                        else
                        {
                            return Json($"Duplicate with Staff Code 1");
                        }
                    }
                    else
                    {
                        return Json(true);
                    }
                }
            }

            return Json($"Invalid Staff Code");
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyMemberCode(string memberCode)
        {
            var memberInfo = await _memberService.GetMemberByCode(memberCode);

            var IsMemberInfoValid = memberInfo != null && memberInfo.ResponseCode == APIResponseCode.SUCCESS ? true : false;

            return Json(IsMemberInfoValid);
        }

        [AcceptVerbs("GET", "POST")]
        public async Task<IActionResult> VerifyStockCode(string stockCode)
        {
            // This verificatio is only use for Outlet people as when they add stock, need to verify if they are from the branch itself and the stock must be tag to the same branch.
            // But if Admin or Offie user role comes in, then they able to do all without these restriction
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (user != null && !string.IsNullOrEmpty(user.BranchUUID) && userRoles != null)
            {
                VerifyStockDTO dto = new VerifyStockDTO()
                {
                    StockCode = stockCode,
                    User_Roles = userRoles.ToList(),
                    User_BranchUUID = user.BranchUUID
                };

                var stockInfo = await _stockService.VerifyStockByCodeAndBranch(dto);

                var IsStockValid = (stockInfo != null && stockInfo.ResponseCode == APIResponseCode.SUCCESS && stockInfo.status == ((int)StockStatusEnum.Available).ToString()) ? true : false;

                return Json(IsStockValid);
            }

            return Json(false);
        }


        #endregion
    }
}
