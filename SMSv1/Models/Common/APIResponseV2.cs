#nullable disable warnings

using SMSv1.JsonProperty;
using Newtonsoft.Json;

namespace SMSv1.Models.Common
{
    public class APIResponseV2
    {
        public string responseCode { get; set; }

        public string responseMsg { get; set; }
        public string createdBy { get; set; }

        [JsonConverter(typeof(JsonPropertyDateTimeConverter))]
        public DateTime createdDate { get; set; }

        public string modifiedBy { get; set; }

        [JsonConverter(typeof(JsonPropertyDateTimeConverter))]
        public DateTime modifiedDate { get; set; }
    }
}
