using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class Staff: APIResponse
    {
        [Required(ErrorMessage = "Staff Code Field is required.")]
        public string staffCode { get; set; }

        [Required(ErrorMessage = "Staff Name Field is required.")]
        public string staffName { get; set; }

        public int? status { get; set; }

        public string? createdBy { get; set; } = string.Empty;

        public DateTime? createdDate { get; set; } = new DateTime? { };

        public string? modifiedBy { get; set; } = string.Empty;

        public DateTime? modifiedDate { get; set; } = new DateTime? { };

        public string? concurrentStamp { get; set; } = string.Empty;


        public string generatedUUID { get; set; } = string.Empty;

        public bool developer { get; set; }

    }
}
