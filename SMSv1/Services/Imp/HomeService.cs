using SMSv1.Integration;
using SMSv1.Models;

namespace SMSv1.Services.Imp
{
    public class HomeService: IHomeService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public HomeService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<Dashboard> GetSummaryOfDashboard(Dashboard model)
        {
            if (model.date == null)
            {
                model.filterDateDisplay = DateTime.Now.ToString("dd-MM-yyyy");
            }

            Dashboard ret = await _integrationAPI.GetSummaryOfDashboard(model.date);
            if (ret != null)
            { 
                ret.filterDateDisplay = model.filterDateDisplay; 
            }
            else
            {
                ret = new Dashboard() 
                { 
                    data = new List<DashboardItem>() {
                        new DashboardItem() {
                            totalBookingBillPreviousDay = "0",
                            totalCashBillPreviousDay = "0",
                            totalStockAddedPreviousDay = "0",
                            totalStockAvailable = "0",
                            totalStockSoldPreviousDay = "0",
                            totalStockTransferredPreviousDay = "0"
                        }
                    }
                };
            }

            return ret;
        }

        public async Task<FilterDailySalesByTransactionTypeByDateRangeResponse> FilterDailySalesByTransactionTypeByDateRange(Dashboard model, string transactionType)
        {
            var request = new FilterDailySalesByTransactionTypeByDateRangeRequest
            {
                date = model.date,
                txnType = transactionType
            };
            FilterDailySalesByTransactionTypeByDateRangeResponse ret = await _integrationAPI.FilterDailySalesByTransactionTypeByDateRange(request);

            if (ret == null)
            {
                ret = new FilterDailySalesByTransactionTypeByDateRangeResponse()
                {
                    data = new List<DailySalesByTransactionType>()
                };
            }
            return ret;
        }
    }
}
