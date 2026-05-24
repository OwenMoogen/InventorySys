namespace SMSv1.Models
{
    public class AuditTrail: APIResponse
    {
        public string module { get; set; }
        public string action { get; set; }
        public string affectedUUID { get; set; }
        public List<AuditTrailDetail> data { get; set; } = new List<AuditTrailDetail>(); //Preset to make it empty list
    }

    public class AuditTrailDetail
    {
        public int recordNo { get; set; }
        public string module { get; set; }
        public string action { get; set; }
        public string affectedGeneratedUUID { get; set; }
        public string valuePrev { get; set; }
        public string valueCurrent { get; set; }
        public DateTime createdDate { get; set; }
        public string status { get; set; }
        public string valuePreviousDenote { get; set; }
        public string valueCurrentDenote { get; set; }
        public string createdBy { get; set; }
        public string fullname { get; set; }
    }
}
