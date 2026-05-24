
namespace SMSv1.Models
{
    public class TransactionMasterBE: APIResponse
    {
        public long recordNo { get; set; }
        public string billCode { get; set; }
        public string staffUUID { get; set; }
        public string staffCode1 { get; set; }
        public string staffName1 { get; set; }
        public string staffUUID2 { get; set; }
        public string staffCode2 { get; set; }
        public string staffName2 { get; set; }
        public string? membershipUUID { get; set; }
        public string? memberCode { get; set; }
        public string? memberName { get; set; }
        public string? memberPhoneNumber { get; set; }
        public string txnType { get; set; }
        public int status { get; set; }
        public string? remarks { get; set; }
        public DateTime txnDate { get; set; }
        public string createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? modifiedDate { get; set; }
        public string concurrentStamp { get; set; }
        public string generatedUUID { get; set; }
        public string branchUUID { get; set; }
        public double txnAmount {  get; set; }
        public List<TransactionDetailBE> transactionDetails { get; set; }
        public List<PaymentBE> payments { get; set; }
        public string customerName { get; set; }
        public string customerContactNo { get; set; }
        public int installmentTerm { get; set; }
    }
}
