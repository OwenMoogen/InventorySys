#nullable disable warnings

namespace SMSv1.DTO
{
    public class VerifyStockDTO
    {
        public string StockCode { get; set; }
        public List<string> User_Roles { get; set; }
        public string User_BranchUUID { get; set; }
    }
}
