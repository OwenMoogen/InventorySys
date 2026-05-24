namespace SMSv1.Models
{
#nullable disable warnings
    public class TransactionDetail
    {
        public int RecordNo { get; set; }
        public string StockUUID { get; set; }
        public string StockCode { get; set; }
        public double Amount { get; set; }
        public string CreatedBy { get; set; }
        public string? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string? ModifiedDate { get; set; }
        public string ConcurrentStamp { get; set; }
        public string GeneratedUUID { get; set; }
        public string Status { get; set; }
    }
}