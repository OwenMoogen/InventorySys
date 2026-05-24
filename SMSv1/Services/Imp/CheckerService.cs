using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.Models.Checker;
using SMSv1.ViewModels;
using System.Text.Json;

namespace SMSv1.Services.Imp
{
    public class CheckerService: ICheckerService
    {
        private readonly IIntegrationAPI _integrationAPI;
        private readonly IStaffService _staffService;
        private readonly IBranchService _branchService;

        public CheckerService(IIntegrationAPI integrationAPI, IStaffService staffService, IBranchService branchService)
        {
            _integrationAPI = integrationAPI;
            _staffService = staffService;
            _branchService = branchService;
        }

        public async Task<GetAllCheckerVM> GetAllChecker(string branchUUID)
        {
            GetAllCheckerVM ret = new GetAllCheckerVM();

            // Calling Integration 
            var apiCheckerTempRet = await _integrationAPI.GetAllChecker();
            var apiCheckerRet = await _integrationAPI.GetAllCompletedBatchChecker();

            if (
                (apiCheckerTempRet != null && apiCheckerTempRet.ResponseCode == APIResponseCode.SUCCESS) &&
                (apiCheckerRet != null && apiCheckerRet.ResponseCode == APIResponseCode.SUCCESS))
            {
                var branchInfo = await _branchService.GetBranchByGUID(branchUUID);

                // Filter by Branch when it is not under HQ
                if (!branchInfo.hq)
                {
                    ret.ResponseCode = apiCheckerTempRet.ResponseCode;
                    ret.ResponseMsg = apiCheckerTempRet.ResponseMsg;
                    ret.stockCheckTempList = apiCheckerTempRet.stockCheckTempList.Where(i => (i?.branch?.generatedUUID ?? string.Empty) == branchUUID).ToList();
                    ret.completedBatch = apiCheckerRet.completedBatch.Where(i => (i?.branch?.generatedUUID ?? string.Empty) == branchUUID).ToList();
                }
                else
                {
                    ret = apiCheckerTempRet;
                    ret.completedBatch = apiCheckerRet.completedBatch;
                }

                ret.stockCheckTempList = ret.stockCheckTempList.OrderByDescending(i => i.createdDate).ToList();
                ret.completedBatch = ret.completedBatch.OrderByDescending(i => i.createdDate).ToList();
            }
            else
            {
                return new GetAllCheckerVM()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        public async Task<Staff> VerifyStaffByStaffCode(string staffCode)
        {
            return await _staffService.GetStaffByCode(staffCode);
        }

        public async Task<AddChecker> AddChecker(string staffList, ApplicationUser user)
        {
            List<string> selectedStaffList = new List<string>();

            #region Validation 
            if (string.IsNullOrEmpty(staffList))
            {
                return new AddChecker()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }
            else
            {
                selectedStaffList = JsonSerializer.Deserialize<List<string>>(staffList);
            }
            #endregion

            // Convert 

            // Integration 
            var apiAddCheckDto = new AddChecker()
            {
                createdBy = user.Id,
                autoGenBatchNo = "Y",
                branchGeneratedUUID = user.BranchUUID ?? string.Empty,
                staffList = selectedStaffList.Select(i => new Staff{ staffCode = i }).ToList()
            };

            // Calling Integration 
            var apiRet = await _integrationAPI.AddChecker(apiAddCheckDto);

            return apiRet;
        }

        public async Task<ResumeChecker> GetChecker(string batchNo)
        {
            ResumeChecker ret = new ResumeChecker();

            if (string.IsNullOrEmpty(batchNo))
            {
                return new ResumeChecker()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            // Calling Integration 
            // Inside here should have Branch Name, Staff List and Scanned Stock
            var apiCheckerRet = await _integrationAPI.GetChecker(batchNo);

            if (apiCheckerRet != null && apiCheckerRet.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = apiCheckerRet;
            }
            else
            {
                return new ResumeChecker()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            return ret;
        }

        public async Task<ResumeChecker> GetChecker(UpdateStockScanned inputDto)
        {
            if (inputDto == null || inputDto.ResponseCode != APIResponseCode.SUCCESS)
            {
                return new ResumeChecker()
                {
                    ResponseCode = inputDto.ResponseCode,
                    ResponseMsg = inputDto.ResponseMsg
                };
            };

            // Calling Integration
            // Inside here should have Branch Name, Staff List and Scanned Stock
            var apiCheckerRet = await _integrationAPI.GetChecker(inputDto.batchNo);

            if (apiCheckerRet != null && apiCheckerRet.ResponseCode == APIResponseCode.SUCCESS)
            {
                return apiCheckerRet;
            }
            else
            {
                return new ResumeChecker()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }
        }

        public async Task<UpdateStockScanned> UpdateChecker(string batchNo, string stockScannedString)
        {
            #region Validation
            if (string.IsNullOrEmpty(batchNo))
            {
                return new UpdateStockScanned()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            if (string.IsNullOrEmpty(stockScannedString) || stockScannedString == "[]")
            {
                return new UpdateStockScanned()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }
            #endregion

            // Create a task for it to do posting at backend
            var ret = await ProcessUpdateCheckerInBackground(batchNo, stockScannedString);

            if (ret != null && ret.ResponseCode == APIResponseCode.SUCCESS)
            {
                return ret;
            }
            else
            {
                return new UpdateStockScanned()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }
        }

        public async Task<UpdateStockScanned> SubmitChecker(string batchNo, ApplicationUser user)
        {
            #region Validation 
            if (string.IsNullOrEmpty(batchNo))
            {
                return new UpdateStockScanned()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            var apiRet = await _integrationAPI.SubmitChecker(batchNo);

            if (apiRet != null && apiRet.ResponseCode == APIResponseCode.SUCCESS)
            {
                return apiRet;
            }
            else
            {
                return new UpdateStockScanned()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
            }

            #endregion
        }
        public async Task<ViewChecker> ViewChecker(string batchNo)
        {
            var apiRet = await _integrationAPI.ViewChecker(batchNo);

            return apiRet;
        }

        #region Private
        public async Task<UpdateStockScanned> ProcessUpdateCheckerInBackground(string batchNo, string stockScannedString)
        {
            // Create a task for it to do posting at backend [No need for now]
            // Split by 5 times to post for each batch
            // Use batchNo, stockScannedString, and also user to do posting 
            var stockList = JsonSerializer.Deserialize<List<string>>(stockScannedString);

            var apiInputDto = new UpdateStockScanned()
            {
                batchNo = batchNo,
                items = stockList.Select(i => new UpdateStockScannedDetail { modelCode = i }).ToList()
            };

            var apiRet = await _integrationAPI.UpdateChecker(apiInputDto);
            // After that return to GET view

            return apiRet;
        }


        #endregion
    }
}
