using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Constant;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class InstallmentPlanService : IInstallmentPlanService
    {
        private readonly IIntegrationAPI _integrationAPI;
        public InstallmentPlanService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<InstallmentPlanResponse> GetInstallmentPlan(int statusID)
        {
            var apiResult = await _integrationAPI.GetInstallmentPlan(statusID);

            if (apiResult != null)
                return apiResult;
            else
                return new InstallmentPlanResponse()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<InstallmentPlan> AddInstallmentPlan(InstallmentPlan InstallmentPlan)
        {
            var apiResult = await _integrationAPI.AddInstallmentPlan(InstallmentPlan);

            if (apiResult != null)
            {
                var installmentPlan = new InstallmentPlan()
                {
                    ResponseCode = apiResult.ResponseCode,
                    ResponseMsg = apiResult.ResponseMsg
                };
                return installmentPlan;
            }
            else
                return new InstallmentPlan()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<InstallmentPlan> GetInstallmentPlanByGUID(string InstallmentPlanGUID)
        {
            InstallmentPlan ret = new InstallmentPlan();

            var apiResult = await _integrationAPI.GetInstallmentPlanByGUID(InstallmentPlanGUID);

            if (apiResult != null)
                return apiResult.installmentPlan;
            else
                return new InstallmentPlan()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<InstallmentPlan> UpdateInstallmentPlan(InstallmentPlan InstallmentPlan)
        {
            InstallmentPlan ret = new InstallmentPlan();

            // Post to Integration
            var apiResult = await _integrationAPI.UpdateInstallmentPlan(InstallmentPlan);

            if (apiResult != null)
            {
                var installmentPlan = new InstallmentPlan()
                {
                    ResponseCode = apiResult.ResponseCode,
                    ResponseMsg = apiResult.ResponseMsg
                };
                return installmentPlan;
            }
            else
                return new InstallmentPlan()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }
    }
}
