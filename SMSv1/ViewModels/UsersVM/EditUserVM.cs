using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models.User;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.ViewModels.UsersVM
{
    public class EditUserVM
    {
        public User User { get; set; } = new User();
        public IList<SelectListItem> UserRolesSelectListItem { get; set; }
        public IList<SelectListItem> StaffSelectListItem { get; set; }

        public IList<SelectListItem> BranchSelectListItem { get; set; }

        [Required]
        [Display(Name = "Roles")]
        public string SelectedRoles { get; set; }


        [Display(Name = "Staff")]
        public string SelectedStaff { get; set; }

    }
}
