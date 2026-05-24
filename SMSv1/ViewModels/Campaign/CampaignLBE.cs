using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class CampaignLBE: APIResponse
    {
        public List<CampaignBE> CampaignsBE {  get; set; }  
    }
}
