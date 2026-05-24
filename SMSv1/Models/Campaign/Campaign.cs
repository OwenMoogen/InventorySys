using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models
{
    public class Campaign : APIResponse
    {
        [Display(Name = "Campaign Code")]
        [Required(ErrorMessage = "Campaign Code is required.")]
        public string CampaignID { get; set; }

        [Display(Name = "Campaign Name")]
        [Required(ErrorMessage = "Campaign Name is required.")]
        public string CampaignName { get; set; }

        [Display(Name = "BND Rate")]
        [Required(ErrorMessage = "BND Rate is required.")]
        [Range(1, 9999999999999999.99)]
        public decimal Amount { get; set; }

        [Display(Name = "MTGold Point")]
        [Required(ErrorMessage = "MTGold Point is required.")]
        [Range(1, int.MaxValue)]
        public decimal MTPoint { get; set; }

        [Display(Name = "Campaign Start Date")]
        [Required(ErrorMessage = "Campaign Start Date is required.")]
        public string CampaignStartDate { get; set; }

        [Display(Name = "Campaign End Date")]
        [Required(ErrorMessage = "Campaign End Date is required.")]
        public string CampaignEndDate { get; set; }

        public string? Remarks { get; set; }

        public string ConcurrentStamp { get; set; }

        public string GeneratedUUID { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public int Status { get; set; }

        [Required(ErrorMessage = "Is Default is required.")]
        public bool IsDefault { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }
    }
}
