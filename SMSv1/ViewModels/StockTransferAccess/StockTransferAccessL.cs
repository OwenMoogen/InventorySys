using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class StockTransferAccessL: APIResponse
    {
        public List<StockTransferAccess> stockTransferAccessList { get; set; } = new List<StockTransferAccess>();
    }
}
