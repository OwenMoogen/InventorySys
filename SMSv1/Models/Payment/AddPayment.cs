using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Enums;
using SMSv1.Helper;

namespace SMSv1.Models
{
    public class AddPayment : APIResponse
    {
        public string BillCode { get; set; }
        public string StaffUUID { get; set; }
        public double Amount { get; set; }
        public string? Remarks { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public int Status { get; set; }
        public string? CreatedDate { get; set; }
        public string? ConcurrentStamp { get; set; }
        public string? GeneratedUUID { get; set; }
        public string PaymentDate { get; set; }
        public string PaymentType { get; set; }
        public string? PaymentTypeReferenceNo { get; set; }
        public List<SelectListItem> PaymentTypeSelectionList { get; set; } = new List<SelectListItem>();
        public string TransactionUUID { get; set; }
        public long TransactionRecordNo { get; set; }
        public AddPayment()
        {
            PaymentTypeSelectionList = CommonHelper.EnumToSelectList<PaymentTypeEnum>();
        }
    }
}
