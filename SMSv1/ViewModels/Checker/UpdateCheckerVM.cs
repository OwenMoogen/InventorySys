using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class UpdateCheckerVM: APIResponse
    {
        public string branchName { get; set; }
        public List<Staff> staffList { get; set; }
        public List<string> scannedStock {  get; set; }

    }
}
