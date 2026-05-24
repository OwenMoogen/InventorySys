namespace SMSv1.Models
{
    public class ResumeChecker: APIResponse
    {
        public string batchNo { get; set; }
        public BranchBE branch { get; set; }
        public List<Staff> staffList { get; set; }
        public List<ResumeCheckerDetails> items { get; set; }
    }

    public class ResumeCheckerDetails
    {
        public int recordNo { get; set; }
        public string batchNo { get; set; }
        public string itemGeneratedUUID { get; set; }
        public string modelCode { get; set; }
    }
}
