// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using SMSv1.Areas.Identity.Data;

namespace SMSv1.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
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
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please
                // visit https://go.microsoft.com/fwlink/?LinkID=532713
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { area = "Identity", code },
                    protocol: Request.Scheme);

                var EmailTemplate = $"<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">\r\n  <tbody>\r\n    <tr>\r\n      <td align=\"center\" bgcolor=\"#e9ecef\">\r\n        <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\">\r\n          <tbody>\r\n            <tr>\r\n              <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:36px 24px 0; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; border-top:3px solid #d4dadf\">\r\n                <h1 style=\"margin:0; font-size:32px; font-weight:700; letter-spacing:-1px; line-height:48px\">\r\n                  Forgot Your Password\r\n                </h1>\r\n              </td>\r\n            </tr>\r\n          </tbody>\r\n        </table>\r\n      </td>\r\n    </tr>\r\n    <tr>\r\n      <td align=\"center\" bgcolor=\"#e9ecef\">\r\n        <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\">\r\n          <tbody>\r\n            <tr>\r\n              <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px\">\r\n                <p style=\"margin:0\">Tap the button below to reset your password. If you didn't request reset password with MT Gold Portal, you can safely delete this email. </p>\r\n              </td>\r\n            </tr>\r\n            <tr>\r\n              <td align=\"left\" bgcolor=\"#ffffff\">\r\n                <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\">\r\n                  <tbody>\r\n                    <tr>\r\n                      <td align=\"center\" bgcolor=\"#ffffff\" style=\"padding:12px\">\r\n                        <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\">\r\n                          <tbody>\r\n                            <tr>\r\n                              <td align=\"center\" bgcolor=\"#000000\" style=\"border-radius:6px\">\r\n                                <a href='{HtmlEncoder.Default.Encode(callbackUrl)}' target=\"_blank\" rel=\"noopener noreferrer\" data-auth=\"NotApplicable\" style=\"display:inline-block; padding:16px 36px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; color:#ffffff; text-decoration:none; border-radius:6px\">Reset Your Password\r\n                                </a>\r\n                              </td>\r\n                            </tr>\r\n                          </tbody>\r\n                        </table>\r\n                      </td>\r\n                    </tr>\r\n                  </tbody>\r\n                </table>\r\n              </td>\r\n            </tr>\r\n            <tr>\r\n              <td align=\"left\" bgcolor=\"#ffffff\" style=\"padding:24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:16px; line-height:24px; border-bottom:3px solid #d4dadf\">\r\n                <p style=\"margin:0\">Regards, <br aria-hidden=\"true\">MT Gold</p>\r\n              </td>\r\n            </tr>\r\n          </tbody>\r\n        </table>\r\n      </td>\r\n    </tr>\r\n    <tr>\r\n      <td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:24px\">\r\n        <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\" style=\"max-width:600px\">\r\n          <tbody>\r\n            <tr>\r\n              <td align=\"center\" bgcolor=\"#e9ecef\" style=\"padding:12px 24px; font-family:'Source Sans Pro',Helvetica,Arial,sans-serif; font-size:14px; line-height:20px; color:#666\">\r\n                <p style=\"margin:0\">You received this email because we received a request for reset password for your account. </p>\r\n              </td>\r\n            </tr>\r\n          </tbody>\r\n        </table>\r\n      </td>\r\n    </tr>\r\n  </tbody>\r\n</table>";

                await _emailSender.SendEmailAsync(Input.Email, "MT GOLD SMS - Forgot your password", EmailTemplate);

                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}
