using SMSv1.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models.User
{
    public class User
    {
        public string ID { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        [Display(Name = "Phone number")]
        [RegularExpression(@"^(\+6)[0-9]{9,11}$", ErrorMessage = "Please insert correct phone number with starting of +6 and contains up to 11 digits")]
        public string PhoneNumber { get; set; }
        public UserStatus StatusID { get; set; }
        public bool EmailConfirmed { get; set; }

        [DisplayName("Branch")]
        [Required]
        public string BranchUUID { get; set; }
    }
}
