using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum TransactionType
    {
        [Description("None")]
        None = 0,
        [Description("Cash")]
        Cash = 1,
        [Description("Booking")]
        Booking = 2
    }
}
