using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class BranchLBE: APIResponse
    {
        public List<BranchBE> branchsBE {  get; set; }
    }
}
