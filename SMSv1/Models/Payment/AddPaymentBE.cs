namespace SMSv1.Models
{
    public class AddPaymentBE : APIResponse
    {
        public string billCode { get; set; }
        public string staffUUID { get; set; }
        public double txnAmount { get; set; }
        public string remarks { get; set; }
        public string createdBy { get; set; }
        public int status { get; set; }
        public DateTime? createdDate { get; set; }
        public string concurrentStamp { get; set; }
        public string generatedUUID { get; set; }
        public DateTime? paymentDate { get; set; }
        public string paymentType { get; set; }
        public string paymentTypeReferencesNo { get; set; }
        public string transactionUUID { get; set; }
        public long masterRecordNo { get; set; }
    }
}
