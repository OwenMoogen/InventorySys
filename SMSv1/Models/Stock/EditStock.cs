
namespace SMSv1.Models
{
    public class EditStock: APIResponse
    {
        public virtual Stock Stock { get; set; }
        public virtual List<BranchBE>? Branches { get; set; }
        public virtual List<StockCat>? StockCats { get; set; }
        public virtual List<StockType>? StockTypes { get; set; }

    }
}
