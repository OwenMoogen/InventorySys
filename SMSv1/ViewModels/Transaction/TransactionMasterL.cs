using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class TransactionMasterL: APIResponse
    {
        public List<TransactionMaster> TransactionMasterList { get; set; }
        public List<TransactionMaster> CompletedBooking { get; set; }
        public List<TransactionMaster> OnGoingBooking { get; set; }
        public List<TransactionMaster> DueBooking { get; set; }
        public List<TransactionMaster> VoidBooking { get; set; }
    }
}
