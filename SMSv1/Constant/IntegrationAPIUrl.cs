namespace SMSv1.Constant
{
    public static class IntegrationAPIUrl
    {
        #region Backend API Module naming
        public static string Campaign = "campaign";
        public static string StockTransferAccess = "stockaccess";
        public static string SystemLookup = "lookup";
        public static string InstallmentPlan = "installment";
        #endregion

        #region Common
        public static string GetByStatus = "/{0}/list/{1}"; // 0 = Modules | 1 = StatusID
        
        public static string ViewByStatus = "/{0}/viewByStatus/{1}"; // 0 = Modules | 1 = StatusID

        public static string Add = "/{0}/create/"; // 0 = Modules | 1 = StatusID

        public static string GetByGUID = "/{0}/viewByUUID/{1}"; // 0 = Modules | 1 = GUID
        
        public static string ViewByGUID = "/{0}/view/{1}"; // 0 = Modules | 1 = GUID

        public static string Update = "/{0}/update/"; // 0 = Modules

        public static string GetListAccess = "/{0}/listaccess/"; // 0 = Modules

        public static string GenerateToken = "/{0}/generatetoken/"; // 0 = Modules

        public static string CheckToken = "/{0}/checktoken/"; // 0 = Modules

        #endregion

        #region Transaction
        public static string VoidTransaction = "/billing/transaction/void";
        public static string GetItemByTransactionUUID = "/billing/getItemByMasterUUID/{transactionUUID}";
        #endregion

        #region Payment
        public static string CheckPaymentByTransactionRecordNo = "/billing/payment/getByMasterRecordNo/{transactionRecordNo}";
        #endregion

        #region System Look Up
        public static string SystemLookUpGetAll =  string.Format("/{0}/getAll", SystemLookup);
        #endregion

        #region Stock Transfer
        public static string GetStockTransferListV2 = "/stockaccess/getStockTransferListV2/";
        public static string GetStockTransferList = "/stockaccess/getStockTransferList/";
        public static string GetStockTransferListByGeneratedUUID = "/stockaccess/getStockTransferListByGeneratedUUID/";
        public static string ApproveTransfer = "/stockaccess/approveTransfer/";
        public static string RejectTransfer = "/stockaccess/rejectTransfer/";
        #endregion

        #region Stock Check
        public static string GetAllBatch = "/stockcheck/getAllBatch";
        public static string GetAllCompletedBatch = "/stockcheck/getAllCompletedBatch";
        public static string AddBatch = "/stockcheck/addBatch";
        public static string ResumeBatch = "/stockcheck/resumeBatch/{batcHNo}";
        public static string SubmitBatch = "/stockcheck/submitBatch/{batcHNo}";
        public static string ViewBatch = "/stockcheck/view/{batcHNo}";
        #endregion

        #region Audit Trail
        public static string GetHistoryAll = "/history/all";
        #endregion

        #region Home
        public static string GetSummaryOfDashboard = "/dashboard/getSummaryOfDashboard/";
        public static string FilterDailySalesByTransactionTypeByDateRange = "/dashboard/getDailySalesByTransactionTypeByDateRange/";
        #endregion

    }
}
