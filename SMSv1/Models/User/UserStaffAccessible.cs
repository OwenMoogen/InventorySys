using System.Text.Json.Serialization;

namespace SMSv1.Models.User
{
    public class UserStaffAccessible
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("staff_code")]
        public string StaffCode { get; set; }

        [JsonPropertyName("user_id")]
        public string UserID { get; set; }

    }
}
