using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Enums;
using SMSv1.Helper;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SMSv1.Models
{
    public class GetStockTransferAccessListResponseModel : APIResponse
    {
        public List<StockTransferAccess> stockAccessList { get; set; }
    }

    public class StockTransferAccess: APIResponse
    {
        [Required(ErrorMessage = "Staff Code Field is required.")]
        public string staffCode { get; set; }
        public string staffName { get; set; }
        public string generatedUUID { get; set; } = string.Empty;

        public string passcode { get; set; } = string.Empty;

        public int status { get; set; } = 0;

        public string statusDisplay => CommonHelper.GetDescription((StockTransferAccessStatusEnum)status);

        public string? updatedBy { get; set; } = string.Empty;

        public DateTime? startDate { get; set; } = new DateTime? { };

        public DateTime? expiredDate { get; set; } = new DateTime? { };

        public string startDateDisplay => CommonHelper.ConvertToFrontendDateTime(startDate);

        public string expiryDateDisplay => CommonHelper.ConvertToFrontendDateTime(expiredDate);

    }

    public class StockTransferAccessAddModel
    {
        public string staffCode { get; set; }
        public string startDateDisplay { get; set; }
        public string expiredDateDisplay { get; set; }
        public DateTime? startDate { get; set; }
        public DateTime? expiredDate { get; set; }

        public List<SelectListItem>? staffList { get; set; }
        public string? generatedUUID { get; set; }

        public int status { get; set; } = (int)StockTransferAccessStatusEnum.Active;
    }

    public class AddStockTransferAccessResponseModel : APIResponse
    {
        public string staffCode { get; set; }
        public string generateUUID { get; set; }
        public string passcode { get; set; }
        public string expiredDate { get; set; }
    }

    public class ValidateStockTransferAccessResponseModel : APIResponse
    {
        public string token { get; set; }
        public string expiredDate { get; set; }
    }
}
