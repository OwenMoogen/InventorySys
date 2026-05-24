namespace SMSv1.Models
{
    public class AddChecker: APIResponse
    {
        public string createdBy { get; set; }
        public string batchNo { get; set; }
        public string autoGenBatchNo { get; set; }
        public string branchGeneratedUUID { get; set; }
        public List<Staff> staffList { get; set; }
    }
}
