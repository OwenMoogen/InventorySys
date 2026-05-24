// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SMSv1.Areas.Identity.Data;
using System.Security.Claims;
using SMSv1.Repositories;
using Newtonsoft.Json;
using SMSv1.Constant;
using SMSv1.Enums;
using SMSv1.Models.User;

namespace SMSv1.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly LoginRepository _loginRepository;
        private readonly UserRepository _userRepository;
        private readonly IEmailSender _emailSender;
        private readonly bool _isSendEmailToDeveloper;
        private readonly SystemSettingRepository _systemSettingRepository;

        public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger, UserManager<ApplicationUser> userManager, LoginRepository loginRepository, 
            UserRepository userRepository, IEmailSender emailSender, IConfiguration configuration, SystemSettingRepository systemSettingRepository)
        {
            _signInManager = signInManager;
            _logger = logger;
            _userManager = userManager;
            _loginRepository = loginRepository;
            _userRepository = userRepository;
            _emailSender = emailSender;
            _isSendEmailToDeveloper = bool.TryParse(configuration["Common:isSendOTPEmailToDeveloper"], out bool result) ? result : false;
            _systemSettingRepository = systemSettingRepository;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string ErrorMessage { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            public string Email { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            //[Required]
            //[DataType(DataType.Password)]
            //public string StaffCode { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            public string OTPCode { get; set; }

            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                // Get Login User Info
                var user = await _userManager.FindByNameAsync(Input.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }

                // Check if Valid Credentials
                var ValidateUserLogin = await _signInManager.CheckPasswordSignInAsync(user, Input.Password, lockoutOnFailure: false);

                if (ValidateUserLogin.Succeeded)
                {
                    // Update Stmaps to avoid multiple logins
                    await _userManager.UpdateSecurityStampAsync(user);
                }

                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    var claims = new List<Claim>();

                    //var user = await _signInManager.UserManager.FindByNameAsync(Input.Email);
                    var roles = await _signInManager.UserManager.GetRolesAsync(user);

                    if (roles.Any())
                    {
                        var roleClaim = string.Join(",", roles);
                        claims.Add(new Claim("Roles", roleClaim));
                    }

                    await _signInManager.SignInWithClaimsAsync(user, Input.RememberMe, claims);

                    _logger.LogInformation("User logged in.");
                    return LocalRedirect(returnUrl);
                }
                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                if (result.IsLockedOut)
                {
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateOTPAsync(string username, string password)
        {
            // 1 is blank username 
            // 2 is invalid user 
            // 3 is invalid user login 
            // 98 is user not required OTP
            // 99 is valid user 
            var resultID = 1;

            resultID = 98;
            return new JsonResult(resultID);

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return new JsonResult(resultID);
            }

            var userChecher = await _userManager.FindByNameAsync(username);

            if (userChecher == null) 
            {
                resultID = 2;
                return new JsonResult(resultID);
            }

            if (userChecher != null)
            {
                if(userChecher.StatusID == (int)UserStatus.Suspended)
                {
                    resultID = 4;
                    return new JsonResult(resultID);
                }

                var user = _userRepository.GetAllUsers(true);
                var roles = _userRepository.GetRoles(true);
                var userRoles = _userRepository.GetAllUserRoles();

                var outletRole = roles.Where(x => x.Name == RoleConstant.Outlet).Select(x => x.ID).ToList();

                if (userRoles.Any(i => !outletRole.Contains(i.RoleID) && i.UserID == userChecher.Id))
                {
                    resultID = 98;
                    return new JsonResult(resultID);
                }


                var ValidateUserLogin = await _signInManager.CheckPasswordSignInAsync(userChecher, password, lockoutOnFailure: false);

                if (!ValidateUserLogin.Succeeded)
                {
                    resultID = 3;
                    return new JsonResult(resultID);
                }

                // 1. to update on OTP to this email input, just return success
                (string, bool) repositoryResult = ("", false);

                repositoryResult = _loginRepository.UpdateUserOTP(username);

                var OTPCode = repositoryResult.Item1;
                bool apiResult = repositoryResult.Item2;

                if (apiResult)
                {
                    resultID = 99;
                    // 2. Get all User with Admin role
                    var EmailTemplate = OTPEmail(OTPCode, username);

                    List<string> userAdminsID = new List<string>();

                    if (_isSendEmailToDeveloper)
                    {
                        var rolesList = roles.Where(x => x.Name == RoleConstant.Admin || x.Name == RoleConstant.Developer).Select(x => x.ID).ToList();
                        userAdminsID = userRoles.Where(x => rolesList.Contains(x.RoleID)).Select(x => x.UserID).ToList();
                    }
                    else
                    {
                        var rolesList = roles.Where(x => x.Name == RoleConstant.Admin).Select(x => x.ID).ToList();
                        userAdminsID = userRoles.Where(x => rolesList.Contains(x.RoleID)).Select(x => x.UserID).ToList();
                    }

                    foreach (var adminId in userAdminsID)
                    {
                        var adminEmail = user.Where(x => x.ID == adminId).Select(x => x.Email).First();

                        // 3. Send email to all Developer and Admin email
                        await _emailSender.SendEmailAsync(adminEmail, "OTP Request", EmailTemplate);
                    }
                }
            }
            
            return new JsonResult(resultID);
        }

        public string OTPEmail(string OTPCode, string username)
        {
            var MainTable = "<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"><tbody>";

            var RowOne = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\">";
            var RowOneTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"><tbody>";
            var RowOneContent = $"<tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:36px 24px 0; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; border-top:3px solid #d4dadf\"> <h1 style=\"margin:0; font-size:32px; font-weight:700; letter-spacing:-1px; line-height:48px\"> OTP Request </h1> </td> </tr>";
            var RowOneTableEnd = $" </tbody></table>";
            var RowOneEnd = $"</td></tr>";
            var RowTwo = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\">";
            var RowTwoTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"> <tbody>";
            var RowTwoContent = $"<tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px\"> <p style=\"margin:0\">Your user with {username} has requested to login into MTGOLD SMS Portal. </p> </td> </tr> <tr> <td align=\"left\" bgcolor=\"#ffffff\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"> <tbody> <tr> <td align=\"center\" bgcolor=\"#ffffff\" style=\"padding:12px\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tbody> <tr> <td align=\"center\" bgcolor=\"white\" style=\"border-radius:6px; font-size:24px\"> {OTPCode} </td> </tr> </tbody> </table> </td> </tr> </tbody> </table> </td> </tr> <tr> <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px; border-bottom:3px solid #d4dadf\"> <p style=\"margin:0\">Regards, <br aria-hidden=\"true\">MT-Gold </p> </td> </tr>";
            var RowTwoTableEnd = $"</tbody> </table>";
            var RowTwoEnd = $"</td></tr>";
            var RowThree = $"<tr><td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:24px\">";
            var RowThreeTable = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\"> <tbody>";
            var RowThreeContent = $"<tr> <td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:12px 24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:14px; line-height:20px; color:#666\"> <p style=\"margin:0\">You received this email because we received an OTP request from your user. </p> </td> </tr>";
            var RowThreeTableEnd = $"</tbody> </table>";
            var RowThreeEnd = $"</td></tr>";
            var MainTableEnd = $"</tbody></table>";

            var emailContent =
                MainTable +
                RowOne + RowOneTable + RowOneContent + RowOneTableEnd + RowOneEnd +
                RowTwo + RowTwoTable + RowTwoContent + RowTwoTableEnd + RowTwoEnd +
                RowThree + RowThreeTable + RowThreeContent + RowThreeTableEnd + RowThreeEnd +
                MainTableEnd;

            return emailContent;
        }


        public async Task<IActionResult> OnPostVerifyOTPAsync(string username, string password, string OTP)
        {
            var systemSetting = _systemSettingRepository.GetSystemSettings();
            var OTPByPassOnOff = systemSetting?.Where(i => i.sys_name == SystemSettingConstant.OTPByPassOnOff)?.FirstOrDefault();
            string OTPByPassOnOffValue = OTPByPassOnOff != null ? OTPByPassOnOff.sys_value_1 : SystemSettingConstant.OTPByPassOnOffDefaultValue;

            if (OTPByPassOnOffValue == "1")
            {
                return new JsonResult(99);
            }

            // 1 is blank username 
            // 2 is invalid user 
            // 3 is invalid user login 
            // 99 is invalid user 
            var resultID = 1;

            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
            {
                return new JsonResult(resultID);
            }

            var userChecher = await _userManager.FindByNameAsync(username);

            if (userChecher == null)
            {
                resultID = 2;
                return new JsonResult(resultID);
            }

            if (userChecher != null)
            {
                if (userChecher.StatusID == (int)UserStatus.Suspended)
                {
                    resultID = 4;
                    return new JsonResult(resultID);
                }

                var ValidateUserLogin = await _signInManager.CheckPasswordSignInAsync(userChecher, password, lockoutOnFailure: false);

                if (!ValidateUserLogin.Succeeded)
                {
                    resultID = 3;
                    return new JsonResult(resultID);
                }

                // I need to verify if the input OTP is correct.
                TimeSpan span = DateTime.Now.Subtract(userChecher.OTPRequestDateTime);
                if (userChecher.OTP != OTP ||  span.Minutes > 15)
                {
                    resultID = 5;
                }
                else
                {
                    resultID = 99;
                }
            }

            return new JsonResult(resultID);
        }
    }
}
