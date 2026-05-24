using Newtonsoft.Json;
using SMSv1.JsonProperty;

namespace SMSv1.Models
{
    public class UpdateStockScanned: APIResponse
    {
        public string createdBy {  get; set; }
        public string batchNo { get; set; }

        [JsonConverter(typeof(JsonPropertyDateTimeConverter))]
        public DateTime createdDate { get; set; }

        public List<UpdateStockScannedDetail> items {  get; set; }
    }

    public class UpdateStockScannedDetail
    {
        public string modelCode { get; set; }
    }
}
