using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class StockCat: APIResponse
    {
        [Required(ErrorMessage = "Category Code Field is required.")]
        public string categoryCode { get; set; }

        [Required(ErrorMessage = "Category Name Field is required.")]
        public string categoryName { get; set; }

        public string? concurrentStamp { get; set; } = string.Empty;

        public string createdBy { get; set; } = string.Empty;

        public DateTime? createdDate { get; set; } = new DateTime? { };

        public string generatedUUID { get; set; } = string.Empty;

        public string? modifiedBy { get; set; } = string.Empty;

        public DateTime? modifiedDate { get; set; } = new DateTime? { };

        [Required(ErrorMessage = "Status Field is required.")]
        public int status { get; set; }

    }
}
