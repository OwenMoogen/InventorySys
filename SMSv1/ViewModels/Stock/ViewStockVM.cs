using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class ViewStockVM: APIResponse
    {
        public EditStock StockInfo { get; set; }
        public AuditTrail AuditTrailInfo { get; set; }
    }
}
