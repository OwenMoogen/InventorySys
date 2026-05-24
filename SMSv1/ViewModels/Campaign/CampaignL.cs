using SMSv1.Models;

namespace SMSv1.ViewModels
{
#nullable disable warnings
    public class CampaignL: APIResponse
    {
        public List<Campaign> Campaigns { get; set; }

        public CampaignDisplay DefaultCampaign { get; set; } = new CampaignDisplay();

        public CampaignDisplay ActiveCampaign { get; set; } = new CampaignDisplay();

        public List<Campaign> ActiveCampaigns { get; set; }

        public List<Campaign> UpcomingCampaigns { get; set; }

        public List<Campaign> ExpiredCampaigns { get; set; }
    }

    public class CampaignDisplay
    {
        public string CampaignName { get; set; }
        public string CampaignRateDescription { get; set;}
    }
}
