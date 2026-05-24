using Microsoft.AspNetCore.Server.IISIntegration;
using SMSv1.Models;
using SMSv1.ViewModels;
using System.Net.NetworkInformation;

namespace SMSv1.Helper
{
    public static class CampaignModelMapping
    {
        public static CampaignL ToCampaignLModelMapping(CampaignLBE inputObj)
        {
            if (inputObj != null)
            {
                return new CampaignL()
                {
                    ResponseCode = inputObj.ResponseCode,
                    ResponseMsg = inputObj.ResponseMsg,
                    Campaigns = ToCampaignListModelMapping(inputObj.CampaignsBE)
                };
            }

            return new CampaignL();
        }

        public static List<Campaign> ToCampaignListModelMapping(List<CampaignBE> inputObj)
        {
            if (inputObj != null && inputObj.Any())
            {
                List<Campaign>? ret = inputObj.Select(x =>
                new Campaign()
                {
                    CampaignID = x.campaignID,
                    CampaignName = x.campaignName,
                    Amount = x.amount,
                    MTPoint = x.mtPoint,
                    CampaignStartDate = CommonHelper.ConvertToFrontendDateTime(x.campaignStartDate),
                    CampaignEndDate = CommonHelper.ConvertToFrontendDateTime(x.campaignEndDate),
                    Remarks = x.remarks,
                    ConcurrentStamp = x.concurrentStamp,
                    GeneratedUUID = x.generatedUUID,
                    Status = x.status,
                    IsDefault = x.isDefault,
                    CreatedBy = x.createdBy,
                    CreatedDate = x.createdDate,
                    ModifiedBy = x.modifiedBy,
                    ModifiedDate = x.modifiedDate,
                    ResponseCode = x.ResponseCode,
                    ResponseMsg = x.ResponseMsg
                }).ToList();

                return ret;
            }

            return new List<Campaign>();
        }

        public static Campaign ToCampaignModelMapping(CampaignBE inputObj)
        {
            if (inputObj != null)
            {
                Campaign ret = new Campaign()
                {
                    CampaignID = inputObj.campaignID,
                    CampaignName = inputObj.campaignName,
                    Amount = inputObj.amount,
                    MTPoint = inputObj.mtPoint,
                    CampaignStartDate = CommonHelper.ConvertToFrontendDateTime(inputObj.campaignStartDate),
                    CampaignEndDate = CommonHelper.ConvertToFrontendDateTime(inputObj.campaignEndDate),
                    Remarks = inputObj.remarks,
                    ConcurrentStamp = inputObj.concurrentStamp,
                    GeneratedUUID = inputObj.generatedUUID,
                    Status = inputObj.status,
                    IsDefault = inputObj.isDefault,
                    CreatedBy = inputObj.createdBy,
                    CreatedDate = inputObj.createdDate,
                    ModifiedBy = inputObj.modifiedBy,
                    ModifiedDate = inputObj.modifiedDate,
                    ResponseCode = inputObj.ResponseCode,
                    ResponseMsg = inputObj.ResponseMsg
                };

                return ret;
            }

            return new Campaign();
        }

        public static CampaignBE ToCampaignBEModelMapping(Campaign inputObj)
        {
            if (inputObj != null)
            {
                CampaignBE ret = new CampaignBE()
                {
                    campaignID = inputObj.CampaignID,
                    campaignName = inputObj.CampaignName,
                    amount = inputObj.Amount,
                    mtPoint = inputObj.MTPoint,
                    campaignStartDate = CommonHelper.ConvertToBackendDateTime(inputObj.CampaignStartDate),
                    campaignEndDate = CommonHelper.ConvertToBackendDateTime(inputObj.CampaignEndDate),
                    remarks = inputObj.Remarks,
                    concurrentStamp = inputObj.ConcurrentStamp,
                    generatedUUID = inputObj.GeneratedUUID,
                    status = inputObj.Status,
                    isDefault = inputObj.IsDefault,
                    createdBy = inputObj.CreatedBy,
                    createdDate = inputObj.CreatedDate,
                    modifiedBy = inputObj.ModifiedBy,
                    modifiedDate = inputObj.ModifiedDate,
                    ResponseCode = inputObj.ResponseCode,
                    ResponseMsg = inputObj.ResponseMsg
                };

                return ret;
            }

            return new CampaignBE();
        }

        public static CampaignBE ToCampaignBEModelMapping(AddCampaign inputObj)
        {
            if (inputObj != null)
            {
                CampaignBE ret = new CampaignBE()
                {
                    campaignID = inputObj.CampaignID,
                    campaignName = inputObj.CampaignName,
                    amount = inputObj.Amount,
                    mtPoint = inputObj.MTPoint,
                    campaignStartDate = CommonHelper.ConvertToBackendDateTime(inputObj.CampaignStartDate),
                    campaignEndDate = CommonHelper.ConvertToBackendDateTime(inputObj.CampaignEndDate),
                    remarks = inputObj.Remarks,
                    status = inputObj.Status,
                    isDefault = inputObj.IsDefault,
                    createdBy = inputObj.CreatedBy
                };

                return ret;
            }

            return new CampaignBE();
        }

    }
}
