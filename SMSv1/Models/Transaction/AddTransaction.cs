using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models
{
    public class AddTransaction: APIResponse
    {
        [Display(Name = "Staff Code 1")]
        [Required(ErrorMessage = "Staff Code 1 is required.")]
        [Remote(action: "VerifyStaffCode1", controller: "BookingMgm", AdditionalFields = nameof(Staff2Code))]
        public string StaffCode { get; set; }


        [Display(Name = "Staff Code 2")]
        [Required(ErrorMessage = "Staff Code 2 is required.")]
        [Remote(action: "VerifyStaffCode2", controller: "BookingMgm", AdditionalFields = nameof(StaffCode))]
        public string Staff2Code { get; set; }

        public bool IsMember { get; set; }

        [Display(Name = "Booking Code")]
        [Required(ErrorMessage = "Booking Code is required.")]
        public string BillCode { get; set; } // Use as Booking Code

        [Display(Name = "Booking Date")]
        [Required(ErrorMessage = "Booking Date is required.")]
        public string BillDate { get; set; } // Use as Booking Date

        [Display(Name = "Member Code")]
        [Remote(action: "VerifyMemberCode", controller: "BookingMgm")]
        public string? MemberCode { get; set; }

        [Display(Name = "Stock")]
        [Required]
        public string BookingStockList { get; set; }

        public double TotalAmount { get; set; }

        public List<SelectListItem> StockSelectionList { get; set; } = new List<SelectListItem>();

        public string CreatedBy { get; set; } = string.Empty;

        public string? CreatedDate { get; set; }

        public string ModifiedBy { get; set; } = string.Empty;

        public string? ModifiedDate { get; set; }

        public string? Remarks { get; set; }

        public string? ConcurrentStamp { get; set; }

        public string? GeneratedUUID { get; set; }

        //[Required(ErrorMessage = "Customer Name is required.")]
        public string CustomerName { get; set; }

        //[Required(ErrorMessage = "Customer Phone Number is required.")]
        [RegularExpression(@"^(\+6)[0-9]{9,11}$", ErrorMessage = "Please insert correct phone number with starting of +6 and contains up to 11 digits")]
        public string CustomerContactNo { get; set; }

        [Required(ErrorMessage = "Installment Term is required.")]
        public int InstallmentTerm { get; set; } // Booking is required but Cash bill optional

        [Required(ErrorMessage = "Initial Payment is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Initial Payment is required.")]
        public double InitialPayment { get; set; }
        [Required(ErrorMessage = "Payment Type is required.")]
        public string PaymentType { get; set; }
        [Required(ErrorMessage = "Payment Reference No is required.")]
        public string PaymentTypeReferencesNo { get; set; }
        public string? PaymentRemarks { get; set; }
        public List<SelectListItem> PaymentTypeSelectionList { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> InstallmentTermSelectionList { get; set; } = new List<SelectListItem>();


        // Using to handle Validation
        [Display(Name = "Stock Code")]
        [Required(ErrorMessage = "Stock Code is required.")]
        [Remote(action: "VerifyStockCode", controller: "BookingMgm", ErrorMessage = "Stock Code is not exist or sold")]
        public string StockCode { get; set; }

        public bool IsCampaignActive { get; set; } = false;

    }

    public class AddTransactionStock
    {
        public string StockCode { get; set; }

        public double StockAmount { get; set; }
    }
}
