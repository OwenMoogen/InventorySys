using SMSv1.Enums;

namespace SMSv1.Models
{
    public class TransactionMaster : APIResponse
    {
        public long RecordNo { get; set; }
        public string BillCode { get; set; }
        public string StaffUUID { get; set; }
        public string StaffCode { get; set; }
        public string StaffName { get; set; }
        public string StaffUUID2 { get; set; }
        public string StaffCode2 { get; set; }
        public string StaffName2 { get; set; }
        public string? MembershipUUID { get; set; }
        public string? MemberCode { get; set; }
        public string? MemberName { get; set; }
        public string? MemberPhoneNumber { get; set; }
        public TransactionType TransactionType { get; set; }
        public TransactionStatus Status { get; set; }
        public string? DisplayStatus { get; set; }
        public string? Remarks { get; set; }
        public string TransactionDate { get; set; }
        public string CreatedBy { get; set; }
        public string? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public string? ModifiedDate { get; set; }
        public string ConcurrentStamp { get; set; }
        public string GeneratedUUID { get; set; }
        public string BranchUUID { get; set; }
        public double TransactionAmount { get; set; }
        public List<TransactionDetail> TransactionDetails { get; set; }
        public List<Payment> Payments { get; set; }
        public double TotalPaymentMade { get; set; } = 0.00;
        public string CustomerName { get; set; }
        public string CustomerContactNo { get; set; }
        public int InstallmentTerm { get; set; } // Booking is required but Cash bill optional
        public int TotalPaymentMadeCount { get; set; } = 0;

    }
}
