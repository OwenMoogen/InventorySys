using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.Enums
{
    public enum PaymentTypeEnum
    {
        [Display(Name = "Cash")]
        Cash = 0,
        [Display(Name = "Online Transfer")]
        OT = 1,
        [Display(Name = "Credit Card")]
        CC = 2
    }
}
