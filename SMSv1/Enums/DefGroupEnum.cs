using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum DefGroupEnum
    {
        [Description("none")]
        none = 0,
        [Description("user")]
        user = 1,
        [Description("branch")]
        branch = 2,
        [Description("staff")]
        staff = 3,
        [Description("member")]
        member = 4,
        [Description("stockcat")]
        stockcat = 5,
        [Description("stocktype")]
        stocktype = 6,
        [Description("stock")]
        stock = 7,
        [Description("campaign")]
        campaign = 8,
        [Description("transaction")]
        transaction = 9,
        [Description("payment")]
        payment = 10,
        [Description("stockTransferAccessSetting")]
        stockTransferAccessSetting = 11,
        [Description("stockTransfer")]
        stockTransfer = 12,
        [Description("defGroup")]
        defGroup = 99
    }
}
