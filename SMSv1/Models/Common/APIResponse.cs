using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class APIResponse
    {
        [JsonPropertyName("responseCode")]
        public string? ResponseCode { get; set; }

        [JsonPropertyName("responseMsg")]
        public string? ResponseMsg { get; set; }
    }
}
