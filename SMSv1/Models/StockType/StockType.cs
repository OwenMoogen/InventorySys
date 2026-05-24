using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class StockType : APIResponse
    {
        public string generatedUUID { get; set; } = string.Empty;

        [Required(ErrorMessage = "Stock Type Code Field is required.")]
        public string stockTypeCode { get; set; }

        [Required(ErrorMessage = "Stock Type Name Field is required.")]
        public string stockTypeName { get; set; }

        [Required(ErrorMessage = "Status Field is required.")]
        public string status { get; set; } = string.Empty;

        public string createdBy { get; set; } = string.Empty;

        public DateTime? createdDate { get; set; } = new DateTime? { };

        public string? modifiedBy { get; set; } = string.Empty;

        public DateTime? modifiedDate { get; set; } = new DateTime? { };

        public string? concurrentStamp { get; set; } = string.Empty;
    }
}
