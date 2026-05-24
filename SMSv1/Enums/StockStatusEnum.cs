using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum StockStatusEnum
    {
        [Description("Void")]
        Void = 0,
        [Description("Available")]
        Available = 1,
        [Description("Reserve")]
        Reserved = 2,
        [Description("Sold")]
        Sold = 3,
        [Description("Transferring")]
        PendingTransfer = 4,
        [Description("Transferred To Supplier")]
        TransferredToSupplier = 5,
        All = 99
    }
}
