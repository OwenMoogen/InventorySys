using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface ICampaignService
    {
        Task<CampaignL> GetCampaigns(int statusID, bool isRequiredOtherInfo);
        Task<Campaign> AddCampaign(AddCampaign campaign);
        Task<Campaign> GetCampaignByGUID(string campaignGUID);
        Task<Campaign> UpdateCampaign(Campaign campaign);
    }
}
