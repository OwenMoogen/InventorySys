using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum StockTransferAccessStatusEnum
    {
        [Description("Inactive")]
        Inactive = 0,
        [Description("Active")]
        Active = 1,
        [Description("Expired")]
        Expired = 2,
    }
}
