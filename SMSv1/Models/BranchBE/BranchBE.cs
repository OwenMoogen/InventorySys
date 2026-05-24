using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models
{
    public class BranchBE: APIResponse
    {
        public Int64 record_no { get; set; } = new Int64();

        [Required(ErrorMessage = "Branch Code Field is required.")]
        public string branchCode { get; set; }

        [Required(ErrorMessage = "Branch Name Field is required.")]
        public string branchName { get; set; }

        public string? status { get; set; } = string.Empty;

        public string createdBy { get; set; } = string.Empty;

        public DateTime? createdDate { get; set; } = new DateTime? { };

        public string? concurrentStamp { get; set; } = string.Empty;

        public string generatedUUID { get; set; } = string.Empty;

        public bool hq { get; set; } = false;

        public string? modifiedBy { get; set; } = string.Empty;

        #region Not in used
        public DateTime? modifiedDate { get; set; } = new DateTime? { };
        #endregion
    }
}
