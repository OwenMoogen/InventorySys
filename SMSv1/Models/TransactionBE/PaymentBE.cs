namespace SMSv1.Models
{
    public class PaymentBE
    {
        public long recordNo { get; set; }
        public string billCode { get; set; }
        public double txnamount { get; set; }
        public string staffUUID { get; set; }
        public string staffCode { get; set; }
        public string staffName { get; set; }
        public string remark { get; set; }
        public string concurrentStamp { get; set; }
        public string generatedUUID { get; set; }
        public string createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? modifiedDate { get; set; }
        public DateTime? paymentDate { get; set; }
        public string paymentType { get; set; }
        public string paymentTypeReferencesNo { get; set; }
    }
}
