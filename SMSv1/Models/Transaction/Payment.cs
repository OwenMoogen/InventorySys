namespace SMSv1.Models
{
    public class Payment
    {
        public long RecordNo { get; set; }
        public string BillCode { get; set; }
        public double TransactionAmount { get; set; }
        public string StaffUUID { get; set; }
        public string StaffCode { get; set; }
        public string StaffName { get; set; }
        public string Remark { get; set; }
        public string ConcurrentStamp { get; set; }
        public string GeneratedUUID { get; set; }
        public string CreatedBy { get; set; }
        public string? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string? ModifiedDate { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentType { get; set; }
        public string PaymentTypeReferencesNo { get; set; }
    }
}
