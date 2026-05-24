namespace SMSv1.Models
{
    public class PaymentMaster: APIResponse
    {
        public decimal TransactionAmount { get; set; }
        public int Status { get; set; }
        public List<PaymentDetail> PaymentDetails { get; set; }
    }
}
