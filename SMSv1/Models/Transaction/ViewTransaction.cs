
namespace SMSv1.Models
{
    public class ViewTransaction: APIResponse
    {
        public TransactionMaster TransactionMaster { get; set; }
        public PaymentL PaymentMaster { get; set; }
        public AddPayment AddPayment { get; set; } = new AddPayment();
    }

}
