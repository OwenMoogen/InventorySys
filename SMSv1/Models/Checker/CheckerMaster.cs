using Newtonsoft.Json;
using SMSv1.JsonProperty;

namespace SMSv1.Models
{
    public class CheckerMaster: APIResponse
    {
        public int recordNo { get; set; }
        public string batchNo { get; set; }
        public bool autoGenBatchNo { get; set; }
        public string generatedUUID { get; set; }
        public string concurrencyStamp { get; set; }

        [JsonConverter(typeof(JsonPropertyDateTimeConverter))]
        public DateTime createdDate { get; set; }
        public string createdBy { get; set; }
        [JsonConverter(typeof(JsonPropertyDateTimeConverter))]
        public DateTime? modifiedDate { get; set; }
        public string modifiedBy { get; set; }
        public string status { get; set; }
        public List<Staff> staffList { get; set; }
        public BranchBE branch { get; set; }
        public int mismatchCount { get; set; }
        public int matchCount { get; set; }
        public int totalCount { get; set; }
    }
}
