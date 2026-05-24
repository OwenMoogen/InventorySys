using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class Stock: APIResponse
    {
        //[JsonPropertyName("record_no")]
        //public Int64 RecordNo { get; set; } = new Int64();

        [Required(ErrorMessage = "Stock Model Code Field is required.")]
        public string modelCode { get; set; }

        [Display(Name ="Description")]
        [Required(ErrorMessage = "Description Field is required.")]
        public string stockName { get; set; }

        [Display(Name = "Remarks")]
        public string? description { get; set; } = string.Empty;

        [DisplayName("Stock Category")]
        public string stockCategoryUUID { get; set; } = string.Empty;

        [DisplayName("Stock Type")]
        public string stockTypeUUID { get; set; } = string.Empty;

        [DisplayName("Branch")]
        public string branchUUID { get; set; } = string.Empty;

        [Range(0, 9999999999999999.99)]
        public decimal weight { get; set; } = new decimal();

        [Required(ErrorMessage = "Unit Field is required.")]
        public String? unit { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int? quantity { get; set; } = 1;

        [Required(ErrorMessage = "Status Field is required.")]
        public string? status { get; set; } = string.Empty;

        public string createdBy { get; set; } = string.Empty;

        public DateTime? createdDate { get; set; } = new DateTime? { };

        public string? modifiedBy { get; set; } = string.Empty;

        public DateTime? modifiedDate { get; set; } = new DateTime? { };

        public string? concurrentStamp { get; set; } = string.Empty;

        public string generatedUUID { get; set; } = string.Empty;

    }
}
