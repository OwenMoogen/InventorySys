using SMSv1.Enums;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models
{
    public class InstallmentPlanResponse : APIResponse
    {
        public List<InstallmentPlan> installmentList { get; set; }
        public InstallmentPlan installmentPlan { get; set; }
    }

    public class InstallmentPlan : APIResponse
    {
        public int recordNo { get; set; } = new int();

        public string generatedUUID { get; set; }
        public string createdBy { get; set; }
        public DateTime? createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? modifiedDate { get; set; }
        public string concurrentTimestamp { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public int? term { get; set; }
        public int? status { get; set; }

        public string statusName => status == null ? "" : ((BranchStatusEnum)status).ToString();
    }
}
