using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMSv1.Areas.Identity.Data;
using Microsoft.AspNetCore.WebUtilities;
using System.Text.Encodings.Web;
using System.Text;
using SMSv1.Models.User;
using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Repositories;
using SMSv1.ViewModels.UsersVM;
using System.Data;
using SMSv1.Constant;
using SMSv1.Services;
using Microsoft.AspNetCore.Authorization;
using SMSv1.Models;

namespace SMSv1.Controllers
{
    [Authorize(Roles = $"{RoleConstant.Developer},{RoleConstant.Admin}")]
    public class UserMgmController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger _logger;
        private readonly IEmailSender _emailSender;
        private readonly UserRepository _userRepository;
        private readonly IBranchService _branchService;

        public UserMgmController(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILoggerFactory loggerFactory,
            IEmailSender emailSender,
            IConfiguration configuration,
            IBranchService branchService
        )
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = loggerFactory.CreateLogger("UserMgmController");
            _emailSender = emailSender;
            _userRepository = new UserRepository(configuration);
            _branchService = branchService;
        }

        public async Task<IActionResult> Index()
        {
            // Curent Login User Info
            var user = await _userManager.GetUserAsync(User);

            bool IsDeveloper = user.IsDeveloper;

            // Create Repo to Get All User
            var userList = _userRepository.GetAllUsers(IsDeveloper);

            // Create Repo to Get Table User Roles Mapping Info
            var userRolesList = _userRepository.GetAllUserRoles();

            // Create Repo to Get Table Roles Info
            var rolesList = _userRepository.GetRoles(true);

            UserIndexVM userIndexVM = new UserIndexVM();
            userIndexVM.userList = userList;
            userIndexVM.userRolesList = userRolesList;
            userIndexVM.rolesList = rolesList;
            userIndexVM.branchSelectListItem = await GetBranchSelectionList();


            if (userList == null || !userList.Any() || userRolesList == null || !userRolesList.Any() || rolesList == null || !rolesList.Any())
            {
                // reset to default
                SetTempDataController("FAILURE", "Kindly Contact Admin");
            }

            ResetTempDataController(new ActionMessageHandler()
            {
                ActionMessageID = TempData["ActionMessageID"] != null ? (ActionMessage)TempData["ActionMessageID"] : ActionMessage.None,
                AlertType = TempData["AlertType"] != null ? TempData["AlertType"] as string : string.Empty,
                Message = TempData["Message"] != null ? TempData["Message"] as string : string.Empty
            });

            _logger.LogInformation(user.FullName + " accessed User Listing.");
            return View(userIndexVM);
        }

        public async Task<IActionResult> Add()
        {
            var AddUserForm = new AddUser();

            // Curent Login User Info
            var user = await _userManager.GetUserAsync(User);

            // Get Roles for Selection List
            AddUserForm.UserRolesSelectListItem = GetRolesSelectionList(user.IsDeveloper);

            // Get Staff for Selection List
            //AddUserForm.StaffSelectListItem = GetStaffSelectionList("");

            // Get Branch for Selection List
            AddUserForm.BranchSelectListItem = await GetBranchSelectionList();

            return View(AddUserForm);
        }

        // [TODO]: Change of adding account from Email to Username (String type)
        public async Task<IActionResult> PostAdd(string Fullname, string Username, string Email, string PhoneNumber, string SelectedRoles, string SelectedStaff, string SelectedBranch)
        {
            if (_userRepository.CheckIfUserExist(Username, Email))
            {
                SetTempDataController("FAILURE", "Username or Email has been used.");
                return RedirectToAction("Index");
            }

            string returnUrl = Url.Content("~/");

            string DefaultPassword = "Test@123";

            var user = CreateUser();

            // Assign User Info
            user.FullName = Fullname;
            user.PhoneNumber = PhoneNumber;
            user.StatusID = 1;
            user.OTP = "000000";
            user.BranchUUID = SelectedBranch;

            await _userStore.SetUserNameAsync(user, Username, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Email, CancellationToken.None);
            var result = await _userManager.CreateAsync(user, DefaultPassword);

            if (result.Succeeded)
            {
                _logger.LogInformation("User created a new account with password.");

                var userId = await _userManager.GetUserIdAsync(user);

                // use the userID to push roles to DB
                List<string> Roles = SelectedRoles.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                _userRepository.UpdateUserRole(userId, Roles);

                // Insert to user_staff_accessible table
                //List<string> staffList = SelectedStaff.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                //_userRepository.UpdateUserStaffAccessible(Email, staffList, userId);

                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                    protocol: Request.Scheme);


                var MainTable = "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"><tbody>";

                var RowOne = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\">";
                var RowOneTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"><tbody>";
                var RowOneContent = $"<tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:36px 24px 0; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; border-top:3px solid #d4dadf\"> <h1 style=\"margin:0; font-size:32px; font-weight:700; letter-spacing:-1px; line-height:48px\"> Activate Your Account </h1> </td> </tr>";
                var RowOneTableEnd = $" </tbody></table>";
                var RowOneEnd = $"</td></tr>";
                var RowTwo = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\">";
                var RowTwoTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"> <tbody>";
                var RowTwoContent = $"<tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px\"> <p style=\"margin:0\">Tap the button below to activate your account. If you didn't request account creation with MT-Gold Portal, you can safely delete this email. </p> </td> </tr> <tr> <td align=\"left\" bgcolor=\"#ffffff\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"> <tbody> <tr> <td align=\"center\" bgcolor=\"#ffffff\" style=\"padding:12px\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tbody> <tr> <td align=\"center\" bgcolor=\"#000000\" style=\"border-radius:6px\"> <a href='{HtmlEncoder.Default.Encode(callbackUrl)}' target=\"_blank\" rel=\"noopener noreferrer\" data-auth=\"NotApplicable\" style=\"display:inline-block; padding:16px 36px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; color:#ffffff; text-decoration:none; border-radius:6px\">Activate Your Account </a> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> <tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px; border-bottom:3px solid #d4dadf\"> <p style=\"margin:0\">Regards, <br aria-hidden=\"true\">MT-Gold </p> </td> </tr>";
                var RowTwoTableEnd = $"</tbody> </table>";
                var RowTwoEnd = $"</td></tr>";
                var RowThree = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:24px\">";
                var RowThreeTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"> <tbody>";
                var RowThreeContent = $"<tr> <td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:12px 24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:14px; line-height:20px; color:#666\"> <p style=\"margin:0\">You received this email because we received an account creation for your email. </p> </td> </tr>";
                var RowThreeTableEnd = $"</tbody> </table>";
                var RowThreeEnd = $"</td></tr>";
                var MainTableEnd = $"</tbody></table>";

                var emailContent =
                    MainTable +
                    RowOne + RowOneTable + RowOneContent + RowOneTableEnd + RowOneEnd +
                    RowTwo + RowTwoTable + RowTwoContent + RowTwoTableEnd + RowTwoEnd +
                    RowThree + RowThreeTable + RowThreeContent + RowThreeTableEnd + RowThreeEnd +
                    MainTableEnd;

                await _emailSender.SendEmailAsync(Email, "Confirm your email", emailContent);

                SetTempDataController("SUCCESS", "New User '" + Email + "' created.");
            }
            else
            {
                SetTempDataController("FAILURE", result.Errors.FirstOrDefault().Description);
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(string ID)
        {
            // Curent Login User Info
            var user = await _userManager.GetUserAsync(User);

            EditUserVM editUserVM = new EditUserVM();
            editUserVM.User = _userRepository.GetUserByID(ID);
            editUserVM.UserRolesSelectListItem = GetRolesSelectionList(user.IsDeveloper);
            //editUserVM.StaffSelectListItem = GetStaffSelectionList(editUserVM.User.ID);

            var userRolesList = _userRepository.GetAllUserRoles().ToList().Where(x => x.UserID == editUserVM.User.ID).ToList();

            foreach (var userRolesSelectItem in editUserVM.UserRolesSelectListItem)
            {
                userRolesSelectItem.Selected = userRolesList.Any(ur => ur.RoleID == userRolesSelectItem.Value);
            }

            //var userStaffList = _userRepository.GetAllUserStaffAccessibleList().Where(x => x.UserID == editUserVM.User.ID).ToList();
            //foreach (var staffSelectItem in editUserVM.StaffSelectListItem)
            //{
            //    staffSelectItem.Selected = userStaffList.Any(ur => ur.StaffCode == staffSelectItem.Value);
            //}

            //editUserVM.SelectedStaff = string.Join(",", userStaffList.Select(x => x.StaffCode));

            // Get Branch for Selection List
            editUserVM.BranchSelectListItem = await GetBranchSelectionList();

            return View(editUserVM);
        }

        // [TODO]: Check if got use Email 
        [HttpPost]
        public IActionResult PostEdit(EditUser editUser, string SelectedStaff, string SelectedBranch)
        {
            // TODO: Need to addon handle when multiple updating same user in the future with ConcurrencyStamp

            // Update User
            var IsUserUpdated = _userRepository.UpdateUser(editUser.User);

            if (IsUserUpdated)
            {
                // Update User Role
                List<string> Roles = editUser.SelectedRoles.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                var IsSuccess = _userRepository.UpdateUserRole(editUser.User.ID, Roles);

                if (IsSuccess)
                {
                    // Update User Staff Accessible
                    // Insert to user_staff_accessible table
                    //List<string> staffList = SelectedStaff.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                    //_userRepository.UpdateUserStaffAccessible(editUser.User.Email, staffList, editUser.User.ID);

                    SetTempDataController("SUCCESS", "User '" + editUser.User.Username + "' updated successfully.");

                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ActionMessageID"] = 5;
                }
            }
            else
            {
                TempData["ActionMessageID"] = 5;
            }

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> ResendActivation(string UserID)
        {
            string returnUrl = Url.Content("~/");

            // [TODO]: Continue here later.
            var user = await _userManager.FindByIdAsync(UserID);

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = user.Id, code = code, returnUrl = returnUrl },
                    protocol: Request.Scheme);

            var MainTable = "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"><tbody>";

            var RowOne = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\">";
            var RowOneTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"><tbody>";
            var RowOneContent = $"<tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:36px 24px 0; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; border-top:3px solid #d4dadf\"> <h1 style=\"margin:0; font-size:32px; font-weight:700; letter-spacing:-1px; line-height:48px\"> Activate Your Account </h1> </td> </tr>";
            var RowOneTableEnd = $" </tbody></table>";
            var RowOneEnd = $"</td></tr>";
            var RowTwo = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\">";
            var RowTwoTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"> <tbody>";
            var RowTwoContent = $"<tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px\"> <p style=\"margin:0\">Tap the button below to activate your account. If you didn't request account creation with MT-Gold Portal, you can safely delete this email. </p> </td> </tr> <tr> <td align=\"left\" bgcolor=\"#ffffff\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"> <tbody> <tr> <td align=\"center\" bgcolor=\"#ffffff\" style=\"padding:12px\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tbody> <tr> <td align=\"center\" bgcolor=\"#000000\" style=\"border-radius:6px\"> <a href='{HtmlEncoder.Default.Encode(callbackUrl)}' target=\"_blank\" rel=\"noopener noreferrer\" data-auth=\"NotApplicable\" style=\"display:inline-block; padding:16px 36px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; color:#ffffff; text-decoration:none; border-radius:6px\">Activate Your Account </a> </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> <tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px; border-bottom:3px solid #d4dadf\"> <p style=\"margin:0\">Regards, <br aria-hidden=\"true\">MT-Gold </p> </td> </tr>";
            var RowTwoTableEnd = $"</tbody> </table>";
            var RowTwoEnd = $"</td></tr>";
            var RowThree = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:24px\">";
            var RowThreeTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"> <tbody>";
            var RowThreeContent = $"<tr> <td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:12px 24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:14px; line-height:20px; color:#666\"> <p style=\"margin:0\">You received this email because we received an account creation for your email. </p> </td> </tr>";
            var RowThreeTableEnd = $"</tbody> </table>";
            var RowThreeEnd = $"</td></tr>";
            var MainTableEnd = $"</tbody></table>";

            var emailContent =
                MainTable +
                RowOne + RowOneTable + RowOneContent + RowOneTableEnd + RowOneEnd +
                RowTwo + RowTwoTable + RowTwoContent + RowTwoTableEnd + RowTwoEnd +
                RowThree + RowThreeTable + RowThreeContent + RowThreeTableEnd + RowThreeEnd +
                MainTableEnd;

            await _emailSender.SendEmailAsync(user.Email, "Confirm your email", emailContent);

            SetTempDataController("SUCCESS", "Email sent to User with '" + user.Email + "' successfully.");

            return RedirectToAction("Index", "UserMgm");
        }


        #region Private Function
        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                    $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }

        private IList<SelectListItem> GetRolesSelectionList(bool IsDeveloper)
        {
            var UserRoleList = _userRepository.GetRoles(IsDeveloper);

            return 
                UserRoleList.Select(role =>
                   new SelectListItem(
                       role.Name,
                       role.ID,
                       false
                   )
                ).ToList();
        }

        private IList<SelectListItem> GetStaffSelectionList(string UserID, bool IsGrabAll = false)
        {
            var StaffList = _userRepository.GetStaffList(UserID, IsGrabAll);

            return
                StaffList.Select(role =>
                   new SelectListItem(
                       role.Name,
                       role.ID,
                       false
                   )
                ).ToList();
        }

        private async Task<IList<SelectListItem>> GetBranchSelectionList()
        {
            var BranchList = await _branchService.GetBranch(APIConstant.ALL);

            if (BranchList != null && BranchList.branchsBE.Any())
            {
                return
                    BranchList.branchsBE.Select(role =>
                       new SelectListItem(
                           role.branchName,
                           role.generatedUUID,
                           false
                       )
                    ).ToList();
            }
            else
            {
                return new List<SelectListItem>();
            }
        }
       

        private void SetTempDataController(string? ResponseCode, string? ResponseMsg)
        {
            APIResponse response = new APIResponse()
            {
                ResponseCode = ResponseCode,
                ResponseMsg = ResponseMsg
            };

            var result = ActionMessageProcessor.SetActionMessageProcessor(response);

            TempData["ActionMessageID"] = result.ActionMessageID;
            TempData["AlertType"] = result.AlertType;
            TempData["Message"] = result.Message;
        }

        private void ResetTempDataController(ActionMessageHandler actionMessageHandler)
        {
            var result = ActionMessageProcessor.ResetActionMessageProcessor(actionMessageHandler);

            TempData["ActionMessageID"] = result.ActionMessageID;
            TempData["AlertType"] = result.AlertType;
            TempData["Message"] = result.Message;
        }

        #endregion
    }
}
