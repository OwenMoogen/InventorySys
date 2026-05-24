using SMSv1.Models;
using SMSv1.Models.Checker;
using SMSv1.Models.Transaction;
using SMSv1.ViewModels;

namespace SMSv1.Integration
{
    public interface IIntegrationAPI
    {
        #region Transaction
        Task<TransactionMasterBE> GetItemListByBillCode(string TransactionCode);
        Task<TransactionMasterBE> GetItemListByTransactionUUID(string TransactionUUID);
        Task<PaymentLBE> CheckPayment(string TransactionCode);
        Task<PaymentLBE> CheckPaymentByTransactionRecordNo(long TransactionRecordNo);
        Task<TransactionMasterLBE> GetTransactionMasters(int StatusID);
        Task<TransactionMasterBE> AddTransaction(TransactionMasterBE transaction);
        Task<AddPaymentBE> AddPayment(AddPaymentBE addPayment);
        Task<TransactionMasterBE> UpdateTransaction(TransactionMasterBE transaction);
        Task<VoidTransactionRespond> VoidTransaction(VoidTransactionDto voidTransactionDto);
        Task<TransactionMasterBE> CompleteBookingTransaction(string TransactionCode);
        #endregion

        #region Branch
        Task<BranchLBE> GetBranch(int StatusID);
        Task<BranchBE> AddBranch(BranchBE branchBE);
        Task<BranchBE> GetBranchByGUID(string generatedUUID);
        Task<BranchBE> UpdateBranch(BranchBE branch);

        #endregion

        #region Member
        Task<MemberLBE> GetMember(int statusID);
        Task<MemberBE> AddMember(MemberBE memberBE);
        Task<MemberBE> GetMemberByGUID(string generatedUUID);
        Task<MemberBE> UpdateMember(MemberBE member);
        Task<MemberBE> RenewMember(MemberBE member);
        Task<MemberBE> GetMemberByCode(string code);
        #endregion

        #region Stock Cat
        Task<StockCatL> GetStockCat(int statusID);
        Task<StockCat> GetStockCatByGUID(string generatedUUID);
        Task<StockCat> UpdateStockCat(StockCat stockCat);
        Task<StockCat> AddStockCat(StockCat stockCat);
        #endregion

        #region Stock Type
        Task<StockTypeL> GetStockType(int statusID);
        Task<StockType> GetStockTypeByGUID(string generatedUUID);
        Task<StockType> UpdateStockType(StockType stockType);
        Task<StockType> AddStockType(StockType stockType);
        #endregion

        #region Stock
        Task<StockL> GetStock(int statusID);
        Task<Stock> GetStockByGUID(string generatedUUID);
        Task<Stock> UpdateStock(Stock stock);
        Task<Stock> AddStock(Stock stock);
        Task<Stock> GetStockByCode(string code);
        #endregion

        #region Stock Transfer Access
        Task<StockTransferAccessL> GetStockTransferAccessStaffListing();
        Task<StockTransferAccess> AddStaffStockTransferAccess(StockTransferAccessAddModel stAccess);
        Task<bool> ValidateStaffStockTransferAccess(StockTransferAccess stAccess);
        #endregion

        #region Stock Transfer
        Task<StockTransferList> GetAllStockTransferV2(DateTime dateFrom, DateTime dateTo);
        Task<GetStockTransferResponse> GetAllStockTransfer(DateTime dateFrom, DateTime dateTo);
        Task<GetStockTransferResponse> GetStockTransferByGUID(string generatedUUID);
        Task<StockTransfer> AddStockTransfer(AddStockTransferRequest stockTransfer);
        Task<UpdateStockTransferModel> ConfirmStockTransfer(UpdateStockTransferModel stReqeust);
        Task<UpdateStockTransferModel> CancelStockTransfer(UpdateStockTransferModel stReqeust);

        #endregion

        #region Staff
        Task<StaffL> GetStaff(int statusID);
        Task<Staff> GetStaffByCode(string code);
        Task<Staff> GetStaffByGUID(string generatedUUID);
        Task<Staff> UpdateStaff(Staff staff);
        Task<Staff> AddStaff(Staff staff);
        #endregion

        #region Campaign
        Task<CampaignLBE> GetCampaigns(int statusID);
        Task<CampaignBE> AddCampaign(CampaignBE CampaignBE);
        Task<CampaignBE> GetCampaignByGUID(string generatedUUID);
        Task<CampaignBE> UpdateCampaign(CampaignBE Campaign);
        #endregion

        #region System Look Up
        Task<SystemLookupL> GetAllSystemLookup();
        #endregion

        #region Stock Check
        Task<GetAllCheckerVM> GetAllChecker();
        Task<GetAllCheckerVM> GetAllCompletedBatchChecker();
        Task<AddChecker> AddChecker(AddChecker apiAddCheckDto);
        Task<ResumeChecker> GetChecker(string batchNo);
        Task<UpdateStockScanned> UpdateChecker(UpdateStockScanned apiUpdateCheckerDto);
        Task<UpdateStockScanned> SubmitChecker(string batchNo);
        Task<ViewChecker> ViewChecker(string batchNo);
        #endregion

        #region Audit Trail
        Task<AuditTrail> GetAuditTrailByModuleByAffectedUUID(string module, string affectedUUID);

        #endregion

        #region Home
        Task<Dashboard> GetSummaryOfDashboard(DateTime? date);
        Task<FilterDailySalesByTransactionTypeByDateRangeResponse> FilterDailySalesByTransactionTypeByDateRange(FilterDailySalesByTransactionTypeByDateRangeRequest request);

        #endregion

        #region InstallmentPlan
        Task<InstallmentPlanResponse> GetInstallmentPlan(int statusID);
        Task<InstallmentPlanResponse> AddInstallmentPlan(InstallmentPlan branchBE);
        Task<InstallmentPlanResponse> GetInstallmentPlanByGUID(string generatedUUID);
        Task<InstallmentPlanResponse> UpdateInstallmentPlan(InstallmentPlan branch);
        #endregion

    }
}