using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum StockTransferStatusEnum
    {
        [Description("Cancelled")]
        Cancelled = 0,
        [Description("Pending")]
        Pending = 1,
        [Description("Confirmed")]
        Confirmed = 2,
    }
}
