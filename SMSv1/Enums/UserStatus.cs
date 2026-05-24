using System.ComponentModel;

namespace SMSv1.Enums
{
    public enum UserStatus
    {
        [Description("Active")]
        Active = 1,

        [Description("Suspended")]
        Suspended = 2
    }
}
