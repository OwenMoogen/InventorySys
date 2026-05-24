namespace SMSv1.Models
{
    public class TransactionDetailBE
    {
        public int recordNo { get; set; }
        public string stockUUID { get; set; }
        public string stockCode { get; set; }
        public double sellingPrice { get; set; }
        public string createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? modifiedDate { get; set; }
        public string concurrentStamp { get; set; }
        public string generatedUUID { get; set; }
    }
}
