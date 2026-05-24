using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace SMSv1.Helper
{
    public static class CommonHelper
    {
        public static DateTime? ConvertToBackendDateTime(string inputStringDate)
        {
            return (DateTime.TryParseExact(inputStringDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime) ? dateTime : null);
        }

        public static string ConvertToFrontendDateTime(DateTime? inputDateTime)
        {
            return inputDateTime?.ToString("dd-MM-yyyy") ?? "";
        }

        public static string GetDescription(Enum en)
        {
            Type type = en.GetType();
            MemberInfo[] memInfo = type.GetMember(en.ToString());

            if (memInfo != null && memInfo.Length > 0)
            {
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attrs != null && attrs.Length > 0)
                {
                    return ((DescriptionAttribute)attrs[0]).Description;
                }
            }
            return en.ToString();
        }

        public static List<SelectListItem> EnumToSelectList<TEnum>() where TEnum : Enum
        {
            return Enum.GetValues(typeof(TEnum))
                       .Cast<TEnum>()
                       .Select(e => new SelectListItem
                       {
                           Value = e.ToString(),
                           Text = e.GetType()
                                   .GetMember(e.ToString())
                                   .First()
                                   .GetCustomAttributes(false)
                                   .OfType<DisplayAttribute>()
                                   .FirstOrDefault()?.Name ?? e.ToString()
                       })
                       .ToList();
        }
    }
}
