using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Enums;
using SMSv1.Models;
using SMSv1.Repositories;
using SMSv1.Services;

namespace SMSv1.Controllers
{
    public class CashBillMgmController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger _logger;
        private readonly ITransactionService _transactionService;

        public CashBillMgmController(UserManager<ApplicationUser> userManager, ILoggerFactory loggerFactory, ITransactionService transactionService)
        {
            _userManager = userManager;
            _logger = loggerFactory.CreateLogger("CashBillMgmController");
            _transactionService = transactionService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var transList = await _transactionService.GetTransactionMasterList(APIConstant.ALL, TransactionType.Cash, user.BranchUUID);

            if (transList == null || transList.ResponseCode != "SUCCESS")
                SetTempDataController(transList.ResponseCode, transList.ResponseMsg);

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            return View(transList.TransactionMasterList);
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
        public async Task<IActionResult> PostAdd(AddTransaction addCashBill)
        {
            var user = await _userManager.GetUserAsync(User);
            ModelState.Remove("InitialPayment");
            ModelState.Remove("InstallmentTerm");
            ModelState.Remove("StockCode");
            ModelState.Remove("CustomerName");
            ModelState.Remove("CustomerContactNo");
            ModelState.Remove("PaymentTypeReferencesNo");
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            addCashBill.CreatedBy = user.Id;

            TransactionMaster booking = await _transactionService.AddTransaction(user, addCashBill, TransactionType.Cash);
            SetTempDataController(booking.ResponseCode, booking.ResponseMsg);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string TransactionCode)
        {
            var trans = await _transactionService.ViewTransaction(TransactionCode);

            if (trans == null || trans.ResponseCode != "SUCCESS")
            {
                SetTempDataController(trans.ResponseCode, trans.ResponseMsg);
                return RedirectToAction("Index");
            }

            return View(trans);
        }

        public async Task<IActionResult> ViewCashBill(string TransactionUUID)
        {
            // Call to Services
            var viewBooking = await _transactionService.ViewTransaction(TransactionUUID);

            if (viewBooking == null || viewBooking.ResponseCode != "SUCCESS")
            {
                SetTempDataController(viewBooking.ResponseCode, viewBooking.ResponseMsg);
                return RedirectToAction("Index");
            }

            return View(viewBooking);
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
