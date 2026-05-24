using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models.User
{
    public class AddUser
    {
        [StringLength(80, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 1)]
        [Required]
        public string FullName { get; set; }

        [StringLength(80, ErrorMessage = "{0} length must be between {2} and {1}.", MinimumLength = 1)]
        public string Username { get; set; }

        public string Email { get; set; }

        [Display(Name = "Phone number")]
        [RegularExpression(@"^(\+6)[0-9]{9,11}$", ErrorMessage = "Please insert correct phone number with starting of +6 and contains up to 11 digits")]
        public string? PhoneNumber { get; set; }

        public IList<SelectListItem> UserRolesSelectListItem { get; set; }

        public IList<SelectListItem> StaffSelectListItem { get; set; }

        public IList<SelectListItem> BranchSelectListItem { get; set; }

        [Required]
        [Display(Name = "Roles")]
        public string SelectedRoles { get; set; }

        [Display(Name = "Staff")]
        public string SelectedStaff { get; set; }

        public string SelectedBranch { get; set; }
    }
}
