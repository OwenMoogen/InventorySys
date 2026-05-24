using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class MemberBE: APIResponse
    {
        [JsonPropertyName("record_no")]
        public Int64 record_no { get; set; } = new Int64();

        [JsonPropertyName("memberCode")]
        [Required(ErrorMessage = "Member Code Field is required.")]
        public string memberCode { get; set; }

        [JsonPropertyName("name")]
        [Required(ErrorMessage = "Name Field is required.")]
        public string name { get; set; }

        //[JsonPropertyName("nric")]
        //[Required(ErrorMessage = "Member NRIC Field is required.")]
        //public string MemberNRIC { get; set; }

        [JsonPropertyName("nric")]
        public string nric { get; set; }

        [JsonPropertyName("phoneNumber")]
        [Required(ErrorMessage = "Phone Number Field is required.")]
        public string phoneNumber { get; set; }

        [JsonPropertyName("startDate")]
        [Required(ErrorMessage = "Start Date Field is required.")]
        public DateTime? startDate { get; set; }

        [JsonPropertyName("expiryDate")]
        //[Required(ErrorMessage = "Expiry Date Field is required.")]
        public DateTime? expiryDate { get; set; } = new DateTime? { };

        [JsonPropertyName("validityPeriod")]
        [Required(ErrorMessage = "Validity Period Field is required.")]
        public int validityPeriod { get; set; } = new Int32();

        [JsonPropertyName("status")]
        public string status { get; set; } = string.Empty;

        [JsonPropertyName("createdBy")]
        public string createdBy { get; set; } = string.Empty;

        [JsonPropertyName("createdDate")]
        public DateTime? createdDate { get; set; } = new DateTime? { };

        [JsonPropertyName("modifiedBy")]
        public string modifiedBy { get; set; } = string.Empty;

        [JsonPropertyName("modifiedDate")]
        public DateTime? modifiedDate { get; set; } = new DateTime? { };

        [JsonPropertyName("concurrentStamp")]
        public string concurrentStamp { get; set; } = string.Empty;

        [JsonPropertyName("generatedUUID")]
        public string generatedUUID { get; set; } = string.Empty;
        public long pointBalance { get; set; } = new long();
    }
}
