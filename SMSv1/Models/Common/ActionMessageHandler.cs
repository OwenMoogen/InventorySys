using SMSv1.Constant;

namespace SMSv1.Models
{
    public class ActionMessageHandler
    {
        public ActionMessage? ActionMessageID { get; set; }
        public string? AlertType { get; set; }
        public string? Message { get; set; }
    }
}
