
namespace SMSv1.Models
{
    public class PaymentLBE: APIResponse
    {
        public string billCode {  get; set; }
        public double txnAmount { get; set; }
        public int status { get; set; }
        public List<PaymentBE> payments { get; set; }
    }
}
