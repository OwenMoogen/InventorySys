namespace SMSv1.Models
{
    public class PaymentDetail
    {
        public int RecordNo { get; set; }
        public string BillCode { get; set; }
        public decimal TransactionAmount { get; set; }
        public string StaffUUID { get; set; }
        public string Remark { get; set; }
        public string ConcurrentStamp { get; set; }
        public string GeneratedUUID { get; set; }
        public string CreatedBy { get; set; }
        public string? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string? ModifiedDate { get; set; }
    }
}
