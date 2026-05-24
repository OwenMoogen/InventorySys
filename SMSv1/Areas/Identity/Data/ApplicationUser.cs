using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SMSv1.Areas.Identity.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; }
    public int StatusID { get; set; }
    public bool IsDeveloper { get; set; }
    public string? OTP { get; set; }
    public DateTime OTPRequestDateTime { get; set; }
    public string? BranchUUID { get; set; }
}

