namespace SMSv1.Models
{
    public class SystemLookUp: APIResponse
    {
        public Int64 recordNo { get; set; }
        public string createdBy { get; set; }
        public string createdDate { get; set; }
        public string lastModifiedBy { get; set; }
        public string lastModifiedDate { get; set; }
        public string status { get; set; }
        public string defGroupId { get; set; }
        public string defGroupName { get; set; }
        public string defId { get; set; }
        public string defName { get; set; }
        public string defValue1 { get; set; }
        public string defValue2 { get; set; }
    }
}
