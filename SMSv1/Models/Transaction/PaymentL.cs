
namespace SMSv1.Models
{
    public class PaymentL: APIResponse
    {
        public double TransactionAmount { get; set; }
        public int Status { get; set; }
        public List<Payment> Payments { get; set; }
    }
}
