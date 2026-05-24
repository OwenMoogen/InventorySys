namespace SMSv1.Models.Transaction
{
    public class VoidTransactionRespond : APIResponse
    {
        public string billCode { get; set; }
        public double txnAmount { get; set; }
        public int status { get; set; }
        public string generatedUUID { get; set; }
    }
}
