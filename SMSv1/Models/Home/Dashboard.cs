using SMSv1.Helper;

namespace SMSv1.Models
{
    public class Dashboard : APIResponse  //Used for API GetSummaryOfDashboard + UI vm
    {
        public List<DashboardItem> data { get; set; }
        public string filterDateDisplay { get; set; } = DateTime.Now.ToString("dd-MM-yyyy");
        public string filterDateDisplayPreviousDay
        {
            get
            {
                var parsedDate = DateTime.ParseExact(filterDateDisplay, "dd-MM-yyyy", null);
                return parsedDate.AddDays(-1).ToString("yyyy-MM-dd");
            }
        }

        public DateTime? date => CommonHelper.ConvertToBackendDateTime(filterDateDisplay);

        public List<DailySalesByTransactionType> cashBillList { get; set; }
        public List<DailySalesByTransactionType> bookingList { get; set; }
    }

    public class DashboardItem
    {
        public string totalStockAvailable { get; set; }
        public string totalStockSoldPreviousDay { get; set; }
        public string totalStockAddedPreviousDay { get; set; }
        public string totalStockTransferredPreviousDay { get; set; }
        public string totalCashBillPreviousDay { get; set; }
        public string totalBookingBillPreviousDay { get; set; }
    }

    public class DailySalesByTransactionType
    {
        public string staffCode { get; set; }
        public string staff1 { get; set; }
        public string staff2 { get; set; }
    }

    public class FilterDailySalesByTransactionTypeByDateRangeRequest : APIResponse
    {
        public string txnType { get; set; }
        public DateTime? date { get; set; }
    }

    public class FilterDailySalesByTransactionTypeByDateRangeResponse : APIResponse
    {
        public List<DailySalesByTransactionType> data { get; set; }
    }
}
