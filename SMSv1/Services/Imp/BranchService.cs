using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Constant;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class BranchService: IBranchService
    {
        private readonly IIntegrationAPI _integrationAPI;
        public BranchService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<BranchLBE> GetBranch(int statusID)
        {
            var apiResult = await _integrationAPI.GetBranch(statusID);

            if (apiResult != null)
                return apiResult;
            else
                return new BranchLBE()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<BranchBE> AddBranch(BranchBE branch)
        {
            //branch.status = ((int)BranchStatusEnum.Active).ToString();

            // Post to Integration
            var apiResult = await _integrationAPI.AddBranch(branch);

            if (apiResult != null)
                return apiResult;
            else
                return new BranchBE()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<BranchBE> GetBranchByGUID(string branchGUID)
        {
            BranchBE ret = new BranchBE();

            // Post to Integration
            var apiResult = await _integrationAPI.GetBranchByGUID(branchGUID);

            if (apiResult != null)
                return apiResult;
            else
                return new BranchBE()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<BranchBE> UpdateBranch(BranchBE branch)
        {
            BranchBE ret = new BranchBE();

            // Post to Integration
            var apiResult = await _integrationAPI.UpdateBranch(branch);

            if (apiResult != null)
                return apiResult;
            else
                return new BranchBE()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = "Something went wrong. Kindly contact Technical."
                };
        }

        public async Task<List<SelectListItem>> GetBranchNameDropdown()
        {
            List<SelectListItem> selectListItems_BranchList = new();

            var branchL = await GetBranch(APIConstant.ALL);
            if (branchL == null || branchL.ResponseCode != APIResponseCode.SUCCESS || branchL.branchsBE == null)
            {
                return selectListItems_BranchList;
            }

            return branchL.branchsBE
                .Select(branch => new SelectListItem
                (
                    branch.branchName,
                    branch.generatedUUID,
                    false
                )).ToList();
        }

    }
}
