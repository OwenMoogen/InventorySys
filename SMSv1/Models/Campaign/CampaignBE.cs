using Newtonsoft.Json;

namespace SMSv1.Models
{
    public class CampaignBE: APIResponse
    {
        public string campaignID { get; set; }
        public string campaignName { get; set; }
        public decimal amount { get; set; }
        public decimal mtPoint { get; set; }
        public DateTime? campaignStartDate { get; set; }
        public DateTime? campaignEndDate { get; set; }
        public string remarks { get; set; }
        public string concurrentStamp { get; set; }
        public string generatedUUID { get; set; }
        public int status { get; set; }
        [JsonProperty("default")]
        public bool isDefault { get; set; }
        public string createdBy { get; set; }
        public DateTime createdDate { get; set; }
        public string modifiedBy { get; set; }
        public DateTime modifiedDate { get; set; }
    }
}
