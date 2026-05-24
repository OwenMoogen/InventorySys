using Microsoft.AspNetCore.Server.IISIntegration;
using SMSv1.Constant;
using SMSv1.Helper;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;
using System.Drawing;

namespace SMSv1.Services.Imp
{
    public class CampaignService: ICampaignService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public CampaignService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<CampaignL> GetCampaigns(int statusID, bool isRequiredOtherInfo = false)
        {
            var ret = new CampaignL();

            var apiResult = await _integrationAPI.GetCampaigns(statusID);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = CampaignModelMapping.ToCampaignLModelMapping(apiResult);

                // Default Value
                ret.DefaultCampaign = new CampaignDisplay()
                {
                    CampaignName = "Default Campaign (Not Applicable)",
                    CampaignRateDescription = "Not Applicable"
                };

                ret.ActiveCampaign = new CampaignDisplay()
                {
                    CampaignName = "Active Campaign (Not Applicable)",
                    CampaignRateDescription = "Not Applicable"
                };


                if (isRequiredOtherInfo && ret != null && ret.Campaigns != null && ret.Campaigns.Any())
                {
                    #region Handle Default Campaign display
                    if (ret.Campaigns.Where(i => i.IsDefault == true).Any())
                    {
                        var defaultCampaign = ret.Campaigns.FirstOrDefault(i => i.IsDefault == true);

                        if (defaultCampaign != null)
                        {
                            ret.DefaultCampaign = new CampaignDisplay()
                            {
                                CampaignName = "Default Campaign (" + defaultCampaign.CampaignName + ")",
                                CampaignRateDescription = "Default Rate BND " + defaultCampaign.Amount.ToString() + " ~ MTGPoints " + defaultCampaign.MTPoint.ToString()
                            };

                            ret.ActiveCampaign = new CampaignDisplay()
                            {
                                CampaignName = "Active Campaign (" + defaultCampaign.CampaignName + ")",
                                CampaignRateDescription = "Default Rate BND " + defaultCampaign.Amount.ToString() + " ~ MTGPoints " + defaultCampaign.MTPoint.ToString()
                            };
                        }
                    }
                    #endregion

                    #region Handle Active Campaign display
                    if (ret.Campaigns.Any(i => CommonHelper.ConvertToBackendDateTime(i.CampaignStartDate) <= DateTime.Now && CommonHelper.ConvertToBackendDateTime(i.CampaignEndDate) >= DateTime.Now && !i.IsDefault))
                    {
                        var activeCampaign = ret.Campaigns.FirstOrDefault(i => CommonHelper.ConvertToBackendDateTime(i.CampaignStartDate) <= DateTime.Now && CommonHelper.ConvertToBackendDateTime(i.CampaignEndDate) >= DateTime.Now && !i.IsDefault);

                        if (activeCampaign != null)
                        {
                            ret.ActiveCampaign = new CampaignDisplay()
                            {
                                CampaignName = "Active Campaign (" + activeCampaign.CampaignName + ")",
                                CampaignRateDescription = "Default Rate BND " + activeCampaign.Amount.ToString() + " ~ MTGPoints " + activeCampaign.MTPoint.ToString()
                            };
                        }
                        
                    }
                    #endregion

                    ret.Campaigns = ret.Campaigns.OrderByDescending(x => CommonHelper.ConvertToBackendDateTime(x.CampaignStartDate)).ToList();

                    // Handle Active Campaign
                    ret.ActiveCampaigns = ret.Campaigns.Where(
                        i => (CommonHelper.ConvertToBackendDateTime(i.CampaignStartDate) <= DateTime.Now && CommonHelper.ConvertToBackendDateTime(i.CampaignEndDate) >= DateTime.Now) || 
                        i.IsDefault
                    ).OrderByDescending(x => x.CampaignStartDate).ToList();

                    // Handle Upcoming Campaign
                    ret.UpcomingCampaigns = ret.Campaigns.Where(i => CommonHelper.ConvertToBackendDateTime(i.CampaignStartDate) > DateTime.Now).OrderBy(x => x.CampaignStartDate).ToList();

                    // Handle Expired Campaign
                    ret.ExpiredCampaigns = ret.Campaigns.Where(i => CommonHelper.ConvertToBackendDateTime(i.CampaignEndDate) < DateTime.Now).OrderByDescending(x => x.CampaignEndDate).ToList();
                }

            }
            else
            {
                ret.DefaultCampaign = new CampaignDisplay()
                {
                    CampaignName = "Default Campaign (Not Applicable)",
                    CampaignRateDescription = "Not Applicable"
                };

                ret.ActiveCampaign = new CampaignDisplay()
                {
                    CampaignName = "Active Campaign (Not Applicable)",
                    CampaignRateDescription = "Not Applicable"
                };

                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<Campaign> AddCampaign(AddCampaign campaign)
        {
            Campaign ret = new Campaign();

            #region Validation
            // If theres a default campaign create before, prompt error message
            //if (campaign.IsDefault)
            //{
            //    var campaignList = await GetCampaigns(APIConstant.ALL);

            //    if(campaignList != null && campaignList.Campaigns.Any() && campaignList.Campaigns.Any(i => i.IsDefault))
            //    {
            //        return new Campaign()
            //        {
            //            ResponseCode = APIResponseCode.DEFAULT_CAMPAIGN_EXIST,
            //            ResponseMsg = APIResponseCode.DEFAULT_CAMPAIGN_EXIST_MSG
            //        };
            //    }
            //}

            // Start and End Date Validation
            if (CommonHelper.ConvertToBackendDateTime(campaign.CampaignStartDate)  > CommonHelper.ConvertToBackendDateTime(campaign.CampaignEndDate))
            {
                return new Campaign()
                {
                    ResponseCode = APIResponseCode.INVALID_START_END_DATE,
                    ResponseMsg = APIResponseCode.INVALID_START_END_DATE_MSG
                };
            }

            if (campaign.IsDefault)
                campaign.CampaignEndDate = null;
            #endregion

            // Convert to backend 
            var campaignBE = CampaignModelMapping.ToCampaignBEModelMapping(campaign);

            // Calling integration api
            var apiResponse = await _integrationAPI.AddCampaign(campaignBE);

            // Convert to frontend
            ret = CampaignModelMapping.ToCampaignModelMapping(apiResponse);

            return ret;
        }

        public async Task<Campaign> GetCampaignByGUID(string campaignGUID)
        {
            var ret = new Campaign();

            // Calling integration api
            var apiResponse = await _integrationAPI.GetCampaignByGUID(campaignGUID);

            // Convert to frontend
            ret = CampaignModelMapping.ToCampaignModelMapping(apiResponse);

            return ret;
        }

        public async Task<Campaign> UpdateCampaign(Campaign campaign)
        {
            var ret = new Campaign();

            #region Validation
            // Start and End Date Validation
            if (CommonHelper.ConvertToBackendDateTime(campaign.CampaignStartDate) > CommonHelper.ConvertToBackendDateTime(campaign.CampaignEndDate))
            {
                return new Campaign()
                {
                    ResponseCode = APIResponseCode.INVALID_START_END_DATE,
                    ResponseMsg = APIResponseCode.INVALID_START_END_DATE_MSG
                };
            }

            if (campaign.IsDefault)
                campaign.CampaignEndDate = null;
            #endregion

            // Convert to backend 
            var campaignBE = CampaignModelMapping.ToCampaignBEModelMapping(campaign);

            // Calling integration api
            var apiResponse = await _integrationAPI.UpdateCampaign(campaignBE);

            // Convert to frontend
            ret = CampaignModelMapping.ToCampaignModelMapping(apiResponse);

            return ret;
        }
    }
}
