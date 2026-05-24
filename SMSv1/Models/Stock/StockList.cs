
namespace SMSv1.Models
{
    public class StockList
    {
        public List<Stock> Stocks { get; set; }
        public List<BranchBE>? Branches { get; set; }
        public List<StockCat>? StockCats { get; set; }
        public List<StockType>? StockTypes { get; set; }
        public int TotalStockAvailable { get; set; }
        public decimal TotalStockWeightAvailable { get; set; }
    }
}
