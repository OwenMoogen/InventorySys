using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models
{
    public class Member
    {
        public Int64 RecordNo { get; set; } = new Int64();

        [Required(ErrorMessage = "Member Code Field is required.")]
        public string MemberCode { get; set; }

        [Required(ErrorMessage = "Name Field is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "NRIC Field is required.")]
        [RegularExpression(@"^[a-zA-Z0-9]*$", ErrorMessage = "Please insert correct NRIC")]
        public string NRIC { get; set; }

        [Required(ErrorMessage = "Phone Number Field is required.")]
        [RegularExpression(@"^(\+6)[0-9]{9,11}$", ErrorMessage = "Please insert correct phone number with starting of +6 and contains up to 11 digits")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Start Date Field is required.")]
        public string? StartDate { get; set; }

        //[Required(ErrorMessage = "Expiry Date Field is required.")]
        public string? ExpiryDate { get; set; } 

        [Required(ErrorMessage = "Validity Period Field is required.")]
        public int ValidityPeriod { get; set; } = new Int32();

        public string Status { get; set; } = string.Empty;

        public string CreatedBy { get; set; } = string.Empty;

        public DateTime? CreatedDate { get; set; } = new DateTime? { };

        public string ModifiedBy { get; set; } = string.Empty;

        public DateTime? ModifiedDate { get; set; } = new DateTime? { };

        public string ConcurrentStamp { get; set; } = string.Empty;

        public string? ResponseCode { get; set; } = string.Empty;

        public string? ResponseMsg { get; set; } = string.Empty;

        public string GeneratedUUID { get; set; } = string.Empty;
        public long PointBalance { get; set; } = new long();
    }
}
