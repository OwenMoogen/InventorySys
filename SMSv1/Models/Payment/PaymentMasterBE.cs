
namespace SMSv1.Models
{
    public class PaymentMasterBE : APIResponse
    {
        public decimal txnAmount { get; set; }
        public int status { get; set; }
        public List<PaymentDetailBE> payments { get; set; }
    }
}
