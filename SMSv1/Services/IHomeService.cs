using SMSv1.Models;

namespace SMSv1.Services
{
    public interface IHomeService
    {
        Task<Dashboard> GetSummaryOfDashboard(Dashboard model);
        Task<FilterDailySalesByTransactionTypeByDateRangeResponse> FilterDailySalesByTransactionTypeByDateRange(Dashboard model, string transactionType);
    }
}
