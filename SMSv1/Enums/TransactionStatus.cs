using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum TransactionStatus
    {
        [Description("Pending")]
        None = 0,
        [Description("Paid")]
        Paid = 1,
        [Description("On-Going")]
        OnGoing = 2,
        [Description("Cancelled")]
        Void = 3
    }

    public enum PaymentStatus
    {
        [Description("Paid")]
        Paid = 1,
        [Description("Cancelled")]
        Void = 3
    }
}
