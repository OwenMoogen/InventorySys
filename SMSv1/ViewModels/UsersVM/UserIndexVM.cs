using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models.User;

namespace SMSv1.ViewModels.UsersVM
{
    public class UserIndexVM
    {
        public IList<User> userList { get; set; }

        public IList<UserRoles> userRolesList { get; set; }

        public IList<RoleSelection> rolesList { get; set; }

        public IList<SelectListItem> branchSelectListItem { get; set; }
    }
}
