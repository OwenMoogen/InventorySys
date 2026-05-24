using MessagePack;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Enums;
using SMSv1.Helper;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.Models.Transaction;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class TransactionService : ITransactionService
    {
        private readonly IIntegrationAPI _integrationAPI;
        private readonly IBranchService _branchService;
        private readonly IStockService _stockService;
        private readonly IStaffService _staffService;
        private readonly IMemberService _memberService;
        private readonly IInstallmentPlanService _installmentPlanService;
        private readonly ICampaignService _campaignService;

        public TransactionService(IIntegrationAPI integrationAPI, IBranchService branchService, IStockService stockService, IStaffService staffService, IMemberService memberService, IInstallmentPlanService installmentPlanService, ICampaignService campaignService)
        {
            _integrationAPI = integrationAPI;
            _branchService = branchService;
            _stockService = stockService;
            _staffService = staffService;
            _memberService = memberService;
            _installmentPlanService = installmentPlanService;
            _campaignService = campaignService;
        }

        public async Task<TransactionMaster> GetItemListByBillCode(string transactionCode)
        {
            TransactionMaster ret = new TransactionMaster();

            // Then services will call to IntegrationAPI services
            var apiResult = await _integrationAPI.GetItemListByBillCode(transactionCode);

            // Then logic handle in Services


            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = TransactionModelMapping.ToTransactionModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            // Then services will return to frontend
            return ret;
        }

        public async Task<TransactionMaster> GetItemListByUUID(string transactionUUID)
        {
            TransactionMaster ret = new TransactionMaster();

            // Then services will call to IntegrationAPI services
            var apiResult = await _integrationAPI.GetItemListByTransactionUUID(transactionUUID);

            // Then logic handle in Services


            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = TransactionModelMapping.ToTransactionModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            // Then services will return to frontend
            return ret;
        }

        public async Task<PaymentL> CheckPayment(string transactionCode)
        {
            PaymentL ret = new PaymentL();

            var apiResult = await _integrationAPI.CheckPayment(transactionCode);

            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = TransactionModelMapping.ToPaymentMasterModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<PaymentL> CheckPaymentByTransactionRecordNo(long transRecNo)
        {
            PaymentL ret = new PaymentL();

            var apiResult = await _integrationAPI.CheckPaymentByTransactionRecordNo(transRecNo);

            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = TransactionModelMapping.ToPaymentMasterModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<ViewTransaction> ViewTransaction(string transactionUUID)
        {
            ViewTransaction ret = new ViewTransaction();

            // Call to Services
            var trans = await GetItemListByUUID(transactionUUID);

            if (trans == null || trans.ResponseCode != APIResponseCode.SUCCESS)
            {
                ret.ResponseCode = trans.ResponseCode;
                ret.ResponseMsg = trans.ResponseMsg;
                return ret;
            }

            var paymentL = await CheckPaymentByTransactionRecordNo(trans.RecordNo);

            //if (paymentL == null || paymentL.ResponseCode != APIResponseCode.SUCCESS)
            //{
            //    ret.ResponseCode = paymentL.ResponseCode;
            //    ret.ResponseMsg = paymentL.ResponseMsg;
            //    return ret;
            //}

            #region Handle DisplayStatus
            if (paymentL != null && paymentL.Payments != null && paymentL.Payments.Any())
            {
                switch (trans.Status)
                {
                    case TransactionStatus.Void:
                    case TransactionStatus.OnGoing:
                        // Call payment to grab payment info
                        double totalPaymentMade = 0;
                        double TransactionAmount = trans.TransactionAmount;

                        if (paymentL != null && paymentL.ResponseCode == APIResponseCode.SUCCESS && paymentL.Payments != null && paymentL.Payments.Count() > 0)
                        {
                            totalPaymentMade = paymentL.Payments.Sum(x => x.TransactionAmount);
                            trans.TotalPaymentMade = totalPaymentMade;
                            trans.TotalPaymentMadeCount = paymentL.Payments.Count();
                        }

                        if (trans.Status == TransactionStatus.Void)
                        {
                            trans.DisplayStatus = "Void";
                            break;
                        }

                        // Need to handle Paid
                        if (totalPaymentMade == TransactionAmount) // Need to call Payment to validate
                        {
                            trans.DisplayStatus = "Completed";
                            break;
                        }

                        // Get Current Month and Maximum Month]
                        // Count by Payment > (TotalAmount / Month * TotalMonthPassed)
                        int InstallmentMonth = trans.InstallmentTerm;
                        var TotalMonthPassed = GetMonthsBetweenDates((DateTime)CommonHelper.ConvertToBackendDateTime(trans.TransactionDate), DateTime.Now);

                        if (TotalMonthPassed == 0) TotalMonthPassed = 1;
                        if (InstallmentMonth == 0) InstallmentMonth = 6; // Default value

                        double AmountRequiredToPay = ((TransactionAmount / InstallmentMonth) * TotalMonthPassed);

                        if (totalPaymentMade >= AmountRequiredToPay) // Need to handle OnGoing
                            trans.DisplayStatus = "In Progress";
                        else // Need to handle Due
                            trans.DisplayStatus = "Due";

                        break;
                    case TransactionStatus.Paid:
                        // Direct set as paid
                        trans.DisplayStatus = "Completed";
                        break;
                }
            }
            else
            {
                paymentL = new PaymentL();
                paymentL.Payments = new List<Payment>();
            }
            #endregion

            ret.TransactionMaster = trans;
            ret.PaymentMaster = paymentL ?? null;
            ret.ResponseCode = APIResponseCode.SUCCESS;
            ret.ResponseMsg = APIResponseCode.SUCCESS.ToString();

            return ret;
        }

        public async Task<TransactionMasterL> GetTransactionMasterList(int statusID, TransactionType transactionType, string branchUUID)
        {
            TransactionMasterL ret = new TransactionMasterL();

            var branchList = await _branchService.GetBranch(APIConstant.ALL);
            var hqBranchDetails = branchList.branchsBE.Where(x => x.hq == true)?.FirstOrDefault();

            var apiResult = await _integrationAPI.GetTransactionMasters(statusID);

            if (apiResult != null)
            {
                ret = TransactionModelMapping.ToTransactionLModelMapping(apiResult);
                ret.TransactionMasterList = ret.TransactionMasterList.Where(x => x.TransactionType == transactionType).ToList();

                if (hqBranchDetails.generatedUUID != branchUUID)
                    ret.TransactionMasterList = ret.TransactionMasterList.Where(x => x.BranchUUID == branchUUID).ToList();

                // Handle split booking information
                if (transactionType == TransactionType.Booking)
                {
                    var CompletedBooking = new List<TransactionMaster>();
                    var OnGoingBooking = new List<TransactionMaster>();
                    var DueBooking = new List<TransactionMaster>();
                    var VoidBooking = new List<TransactionMaster>();

                    ParallelOptions parallelOptions = new ParallelOptions() { MaxDegreeOfParallelism = 2 };
                    await Parallel.ForEachAsync(ret.TransactionMasterList, parallelOptions, async (item, cancellationToken) =>
                    {

                        switch (item.Status)
                        {
                            case TransactionStatus.Void:
                            case TransactionStatus.OnGoing:
                                //var billCode = item.BillCode.Contains("-VOID") ? item.BillCode.Replace("-VOID", "") : item.BillCode;
                                var transactionRecNo = item.RecordNo;

                                // Call payment to grab payment info
                                //var paymentL = await CheckPayment(billCode);
                                var paymentL = await CheckPaymentByTransactionRecordNo(transactionRecNo);
                                double totalPaymentMade = 0;
                                double TransactionAmount = item.TransactionAmount;

                                if (paymentL != null && paymentL.ResponseCode == APIResponseCode.SUCCESS && paymentL.Payments != null && paymentL.Payments.Count() > 0)
                                {
                                    totalPaymentMade = paymentL.Payments.Sum(x => x.TransactionAmount);
                                    item.TotalPaymentMade = totalPaymentMade;
                                    item.TotalPaymentMadeCount = paymentL.Payments.Count();
                                }

                                if (item.Status == TransactionStatus.Void)
                                {
                                    VoidBooking.Add(item);
                                    break;
                                }

                                // Need to handle Paid
                                if (totalPaymentMade == TransactionAmount) // Need to call Payment to validate
                                {
                                    CompletedBooking.Add(item);
                                    break;
                                }

                                // Get Current Month and Maximum Month]
                                // Count by Payment > (TotalAmount / Month * TotalMonthPassed)
                                int InstallmentMonth = item.InstallmentTerm;
                                var TotalMonthPassed = GetMonthsBetweenDates((DateTime)CommonHelper.ConvertToBackendDateTime(item.TransactionDate), DateTime.Now);

                                if (TotalMonthPassed == 0) TotalMonthPassed = 1;
                                if (InstallmentMonth == 0) InstallmentMonth = 6; // Default value

                                double AmountRequiredToPay = ((TransactionAmount / InstallmentMonth) * TotalMonthPassed);

                                if (totalPaymentMade >= AmountRequiredToPay) // Need to handle OnGoing
                                    OnGoingBooking.Add(item);
                                else // Need to handle Due
                                    DueBooking.Add(item);

                                break;
                            case TransactionStatus.Paid:
                                // Direct set as paid
                                CompletedBooking.Add(item);
                                break;
                        }
                    });

                    ret.CompletedBooking = CompletedBooking;
                    ret.OnGoingBooking = OnGoingBooking;
                    ret.DueBooking = DueBooking;
                    ret.VoidBooking = VoidBooking;
                }
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
                ret.TransactionMasterList = new List<TransactionMaster> { };
            }

            return ret;
        }

        public async Task<AddTransaction> PrepareAddTransaction(ApplicationUser user)
        {
            AddTransaction ret = new AddTransaction();

            var branchList = await _branchService.GetBranch(APIConstant.ALL);

            var hqBranchDetails = branchList.branchsBE.Where(x => x.hq == true)?.FirstOrDefault();

            var stockL = await _stockService.GetStock(APIConstant.ALL);

            if (stockL == null || stockL.stocks == null || !stockL.stocks.Any())
            {
                return new AddTransaction()
                {
                    ResponseCode = APIResponseCode.STOCK_NOT_AVAILABLE,
                    ResponseMsg = APIResponseCode.STOCK_NOT_AVAILABLE_MSG
                };
            }

            // HQ can see all
            // Outlet only can see them self
            if (hqBranchDetails != null)
            {
                List<Stock> stocks = stockL.stocks.ToList();

                stocks = stocks.Where(x => x.status == "1").ToList();

                if (stocks != null && stocks.Any())
                {
                    // If its not User from HQ, then return User Branch Stock for Selection 
                    if (user.BranchUUID != hqBranchDetails.generatedUUID)
                    {
                        stocks = stocks.Where(x => x.branchUUID == user.BranchUUID).ToList();
                    }

                    ret.StockSelectionList = stocks.Select(x =>
                    {
                        return new SelectListItem { Text = x.modelCode, Value = x.modelCode };
                    }).ToList();
                }
            }

            ret.PaymentTypeSelectionList = CommonHelper.EnumToSelectList<PaymentTypeEnum>();

            var apiInstallmentPlanRet = await _installmentPlanService.GetInstallmentPlan(APIConstant.ACTIVE);

            if (apiInstallmentPlanRet != null && apiInstallmentPlanRet.installmentList != null && apiInstallmentPlanRet.installmentList.Any())
            {
                ret.InstallmentTermSelectionList = apiInstallmentPlanRet.installmentList.Select(x =>
                {
                    return new SelectListItem { Text = x.name, Value = x.term.ToString(), Selected = false};
                }).ToList();
            }

            // Campaign checker
            var campaignList = await _campaignService.GetCampaigns(APIConstant.ALL, false);
            if (campaignList != null && campaignList.Campaigns != null && campaignList.Campaigns.Any())
            {
                ret.IsCampaignActive = campaignList.Campaigns.Any(i => 
                    CommonHelper.ConvertToBackendDateTime(i.CampaignStartDate) <= DateTime.Now && CommonHelper.ConvertToBackendDateTime(i.CampaignEndDate) >= DateTime.Now ||
                    CommonHelper.ConvertToBackendDateTime(i.CampaignStartDate) <= DateTime.Now && i.IsDefault
                );
            }

            // Nothing happen then amend status as SUCCESS
            ret.ResponseCode = APIResponseCode.SUCCESS;
            ret.ResponseMsg = APIResponseCode.SUCCESS;

            return ret;
        }

        public async Task<TransactionMaster> AddTransaction(ApplicationUser user, AddTransaction transaction, TransactionType transactionType)
        {
            #region Validation
            // [TODO]: Future need handle more validation to avoid human mistake
            if (string.IsNullOrEmpty(transaction.CustomerName) && string.IsNullOrEmpty(transaction.CustomerContactNo) && string.IsNullOrEmpty(transaction.MemberCode))
            {
                return new TransactionMaster()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Customer or Member is required!"
                };
            }

            if (string.IsNullOrEmpty(transaction.BookingStockList))
            {
                return new TransactionMaster()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Stock selection submitted empty!"
                };
            }

            // Check if any campaign exist


            #endregion


            var membershipUUID = !string.IsNullOrEmpty(transaction.MemberCode) ? (await _memberService.GetMemberByCode(transaction.MemberCode)).GeneratedUUID : null;
            var status = (transactionType == TransactionType.Booking) ? TransactionStatus.OnGoing : TransactionStatus.Paid;
            var stockL = await _stockService.GetStock(APIConstant.ALL);

            List<TransactionDetail> stockSelection = new List<TransactionDetail>();

            if (!string.IsNullOrEmpty(transaction.BookingStockList))
            {
                var stocks = JsonConvert.DeserializeObject<List<AddTransactionStock>>(transaction.BookingStockList);

                if (stocks != null && stocks.Any())
                {
                    stockSelection = stocks.Select(x =>
                    {
                        var stock = stockL.stocks.FirstOrDefault(i => i.modelCode == x.StockCode);

                        return new TransactionDetail
                        {
                            StockCode = x.StockCode,
                            StockUUID = stock?.generatedUUID ?? string.Empty, // avoid null ref
                            Amount = x.StockAmount,
                            Status = stock?.status ?? string.Empty
                        };
                    }).ToList();
                }
            }

            if (stockSelection.Any(i => string.IsNullOrEmpty(i.StockUUID) || string.IsNullOrEmpty(i.Status)))
            {
                var stockCodeIssueList = string.Join(",", stockSelection.Where(i => string.IsNullOrEmpty(i.StockUUID)).Select(x => x.StockCode).ToList());

                return new TransactionMaster()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Stock selections got issues [" + stockCodeIssueList + "]"
                };
            }

            TransactionMaster addFormDTO = new TransactionMaster()
            {
                BillCode = transaction.BillCode,
                StaffUUID = (await _staffService.GetStaffByCode(transaction.StaffCode)).generatedUUID,
                StaffUUID2 = (transactionType == TransactionType.Booking) ? string.Empty : (await _staffService.GetStaffByCode(transaction.Staff2Code)).generatedUUID,
                MembershipUUID = membershipUUID,
                TransactionType = transactionType,
                Status = status,
                Remarks = transaction.Remarks,
                TransactionDate = transaction.BillDate,
                CreatedBy = transaction.CreatedBy,
                BranchUUID = user.BranchUUID,
                TransactionDetails = stockSelection,
                TransactionAmount = transaction.TotalAmount,
                CustomerName = transaction.CustomerName,
                CustomerContactNo = transaction.CustomerContactNo,
                InstallmentTerm = (transactionType == TransactionType.Booking) ? transaction.InstallmentTerm : 0
            };

            // [TODO]: Handle Mapping
            var transactionBE = TransactionModelMapping.ToTransactionModelBEMapping(addFormDTO);

            var addFormAPIRet = await _integrationAPI.AddTransaction(transactionBE);

            TransactionMaster ret = TransactionModelMapping.ToTransactionModelMapping(addFormAPIRet);

            if (ret.ResponseCode != APIResponseCode.SUCCESS)
                return ret;

            #region Add Initial Payment
            AddPayment addPayment = new AddPayment();
            // [TODO]: Handle Payment Mapping
            if (transactionType == TransactionType.Booking)
            {
                addPayment = new AddPayment()
                {
                    BillCode = transaction.BillCode,
                    StaffUUID = (await _staffService.GetStaffByCode(transaction.StaffCode)).generatedUUID,
                    Amount = transaction.InitialPayment,
                    CreatedBy = transaction.CreatedBy,
                    PaymentDate = CommonHelper.ConvertToFrontendDateTime(DateTime.Now),
                    Status = (int)PaymentStatus.Paid,
                    PaymentType = transaction.PaymentType,
                    PaymentTypeReferenceNo = transaction.PaymentTypeReferencesNo,
                    Remarks = transaction.PaymentRemarks,
                    TransactionUUID = ret.GeneratedUUID,
                    TransactionRecordNo = ret.RecordNo
                };
            }
            else
            {
                addPayment = new AddPayment()
                {
                    BillCode = transaction.BillCode,
                    StaffUUID = (await _staffService.GetStaffByCode(transaction.StaffCode)).generatedUUID,
                    Amount = transaction.TotalAmount,
                    CreatedBy = transaction.CreatedBy,
                    PaymentDate = CommonHelper.ConvertToFrontendDateTime(DateTime.Now),
                    Status = (int)PaymentStatus.Paid,
                    PaymentType = transaction.PaymentType,
                    PaymentTypeReferenceNo = transaction.PaymentTypeReferencesNo,
                    Remarks = transaction.PaymentRemarks,
                    TransactionUUID = ret.GeneratedUUID,
                    TransactionRecordNo = ret.RecordNo
                };
            }

            var apiAddPaymentResponse = await AddPayment(addPayment);

            if (apiAddPaymentResponse == null || apiAddPaymentResponse.ResponseCode != APIResponseCode.SUCCESS)
            {
                ret.ResponseCode = APIResponseCode.PAYMENT_FAILED_TO_ADD;
                ret.ResponseMsg = APIResponseCode.PAYMENT_FAILED_TO_ADD_MSG;
            }
            #endregion

            return ret;
        }

        public async Task<AddPayment> AddPayment(AddPayment addPayment)
        {
            #region Validation
            if (addPayment == null || addPayment.TransactionRecordNo == 0 || string.IsNullOrEmpty(addPayment.TransactionUUID))
            {
                return new AddPayment()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Transaction Record not found! Please contact developer!"
                };
            }

            #endregion

            var transInfo = await ViewTransaction(addPayment.TransactionUUID);
            var totalPaymentMade = transInfo.PaymentMaster.Payments.Sum(i => i.TransactionAmount);
            #region Validation

            if ((totalPaymentMade + addPayment.Amount) > transInfo.TransactionMaster.TransactionAmount)
            {
                return new AddPayment()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Amount Paid exceed Total Amount!"
                };
            }

            #endregion

            var addPaymentBE = TransactionModelMapping.ToPaymentBEModelMapping(addPayment);

            var apiAddPaymentResponse = await _integrationAPI.AddPayment(addPaymentBE);

            AddPayment ret = TransactionModelMapping.ToPaymentModelMapping(apiAddPaymentResponse);

            // Remap request UUID back to the return value
            ret.TransactionUUID = addPayment.TransactionUUID;
            ret.TransactionRecordNo = addPayment.TransactionRecordNo;

            return ret;
        }

        public async Task<VoidTransactionRespond> VoidTransaction(ApplicationUser user, VoidTransactionDto voidTransactionDto)
        {
            // [TODO]: Need to addon ModifiedBy & Date so can display  
            var ret = await _integrationAPI.VoidTransaction(voidTransactionDto);

            return ret;
        }

        #region Private 
        private static int GetMonthsBetweenDates(DateTime startDate, DateTime endDate)
        {
            // Calculate the difference in years and months
            int monthsDifference = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

            // If the day of the end date is earlier in the month than the start date, subtract 1 month
            if (endDate.Day < startDate.Day)
            {
                monthsDifference--;
            }

            return monthsDifference;
        }

        #endregion
    }
}
