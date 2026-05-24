namespace SMSv1.Constant
{
    public class APIResponseCode
    {
        public const string SUCCESS = "SUCCESS"; // General Response Code for all API GET

        public const string FAILURE = "FAILURE"; // General Response Code for all API GET
        public const string FAILURE_MSG = "Something went wrong! Kindly contact support."; // General Response Code for all API GET

        public const string DESEREALIZE_ERROR = "DESEREALIZE_ERROR"; // General Response Code for all API GET

        public const string EMPTY_OBJECT = "EMPTY_OBJECT"; // General Response Code for Deserealized

        #region Branch
        public const string BRANCH_NOT_EXISTS = "BRANCH_NOT_EXISTS";
        #endregion

        #region Transaction
        // Frontend
        public const string TRANSACTION_AMOUNT_NOT_QUALIFY = "TRANSACTION_AMOUNT_NOT_QUALIFY";
        public const string TRANSACTION_AMOUNT_NOT_QUALIFY_MSG = "Total Amount is lesser than original transaction.";

        public const string STOCK_NOT_AVAILABLE = "STOCK_NOT_AVAILABLE";
        public const string STOCK_NOT_AVAILABLE_MSG = "Not Stock Available.";

        // Backend
        public const string TRANSACTION_BILL_CODE_IS_EXISTS = "TRANSACTION_BILL_CODE_IS_EXISTS";
        public const string TRANSACTION_BILL_CODE_NOT_EXISTS = "TRANSACTION_BILL_CODE_NOT_EXISTS";
        public const string TRANSACTION_BILL_UUID_NOT_EXISTS = "TRANSACTION_BILL_UUID_NOT_EXISTS";
        public const string RECORD_CHANGED = "RECORD_CHANGED";
        public const string TRANSACTION_BILL_CODE_DOES_NOT_MATCH_UUID = "TRANSACTION_BILL_CODE_DOES_NOT_MATCH_UUID";
        #endregion

        #region Payment
        // Frontend
        public const string PAYMENT_FAILED_TO_ADD = "PAYMENT_FAILED_TO_ADD";
        public const string PAYMENT_FAILED_TO_ADD_MSG = "Payment Failed to add.";

        // Backend
        public const string PAYMENT_NOT_EXISTS = "PAYMENT_NOT_EXISTS";
        #endregion

        #region Stock Cat
        public const string STOCK_CAT_NAME_EXISTS = "STOCK_CAT_NAME_EXISTS";
        public const string STOCK_CAT_NAME_EXISTS_MSG = "Stock Category Name has been used.";

        #endregion

        #region Stock Cat
        public const string STOCK_TYPE_NAME_EXISTS = "STOCK_TYPE_NAME_EXISTS";
        public const string STOCK_TYPE_NAME_EXISTS_MSG = "Stock Type Name has been used.";

        #endregion

        #region Campaign
        public const string INVALID_START_END_DATE = "INVALID_START_END_DATE";
        public const string INVALID_START_END_DATE_MSG = "Invalid Start and End Date";
        #endregion

        #region Stock
        public const string STOCK_CODE_EXIST = "STOCK_CODE_EXIST";
        public const string STOCK_CODE_EXIST_MSG = "Stock Code has been used.";
        #endregion
    }
}
