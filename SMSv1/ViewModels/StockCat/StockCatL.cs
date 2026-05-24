using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class StockCatL: APIResponse
    {
        public List<StockCat> stockCats { get; set; } = new List<StockCat>();
    }
}
