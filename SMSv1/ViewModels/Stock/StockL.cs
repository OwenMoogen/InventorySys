using SMSv1.Models;

namespace SMSv1.ViewModels
{
#nullable disable warnings
    public class StockL: APIResponse
    {
        public List<Stock> stocks { get; set; }
    }
}
