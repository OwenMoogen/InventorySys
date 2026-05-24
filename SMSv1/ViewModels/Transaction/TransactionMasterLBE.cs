using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class TransactionMasterLBE: APIResponse
    {
        public List<TransactionMasterBE> transactionsMasterLBE { get; set; }
    }
}
