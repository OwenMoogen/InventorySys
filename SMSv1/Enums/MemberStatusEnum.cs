using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum MemberStatusEnum
    {
        [Description("Active")]
        Active = 1,
        [Description("Suspended")]
        Suspended = 2,
        [Description("Expired")]
        Expired = 3
    }
}
