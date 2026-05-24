using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class GetAllCheckerVM: APIResponse
    {
        public List<CheckerMaster> stockCheckTempList { get; set; }
        public List<CheckerMaster> completedBatch { get; set; }
    }
}
