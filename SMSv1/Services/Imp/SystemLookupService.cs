using SMSv1.Constant;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class SystemLookupService: ISystemLookupService
    {

        private readonly IIntegrationAPI _integrationAPI;
        public SystemLookupService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        #region API 
        // API Get 
        public async Task<SystemLookupL> GetAllSystemLookup()
        {
            var apiResult = await _integrationAPI.GetAllSystemLookup();

            if (apiResult != null)
                return apiResult;
            else
                return new SystemLookupL()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
        }

        // API Create
        public async Task<SystemLookUp> AddBranch(SystemLookUp inputDto)
        {
            //branch.status = ((int)BranchStatusEnum.Active).ToString();

            // Post to Integration
            //var apiResult = await _integrationAPI.AddBranch(inputDto);
            var apiResult = new SystemLookUp();

            if (apiResult != null)
                return apiResult;
            else
                return new SystemLookUp()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
        }


        // API Update
        public async Task<SystemLookUp> UpdateBranch(SystemLookUp SystemLookUp)
        {
            SystemLookUp ret = new SystemLookUp();

            // Post to Integration
            //var apiResult = await _integrationAPI.UpdateBranch(SystemLookUp);

            //if (apiResult != null)
            //    return apiResult;
            //else
                return new SystemLookUp()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
        }

        #endregion



    }
}
