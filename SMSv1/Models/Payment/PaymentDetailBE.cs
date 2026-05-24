namespace SMSv1.Models
{
    public class PaymentDetailBE
    {
        public int recordNo { get; set; }
        public string billCode { get; set; }
        public decimal txnamount { get; set; }
        public string staffUUID { get; set; }
        public string remark { get; set; }
        public string concurrentStamp { get; set; }
        public string generatedUUID { get; set; }
        public string createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? modifiedDate { get; set; }
    }
}
