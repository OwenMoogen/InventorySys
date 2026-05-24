using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Areas.Identity.Data;
using SMSv1.Constant;
using SMSv1.DTO;
using SMSv1.Enums;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.Repositories;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class StockService : IStockService
    {
        private readonly IIntegrationAPI _integrationAPI;
        private readonly IBranchService _branchService;
        private readonly IStockCatService _stockCatService;
        private readonly IStockTypeService _stockTypeService;
        private readonly string _moduleType = "stock";
        private readonly UserRepository _userRepository;
        private readonly IStaffService _staffService;

        public StockService(IIntegrationAPI integrationAPI, IBranchService branchService, IStockCatService stockCatService, IStockTypeService stockTypeService, IConfiguration configuration, IStaffService staffService)
        {
            _integrationAPI = integrationAPI;
            _branchService = branchService;
            _stockCatService = stockCatService;
            _stockTypeService = stockTypeService;
            _userRepository = new UserRepository(configuration);
            _staffService = staffService;
        }

        public async Task<StockL> GetStock(int statusID)
        {
            StockL ret = await _integrationAPI.GetStock(statusID);

            return ret;
        }

        // [TODO]: Addon Validation
        public async Task<StockList> PrepareStockList()
        {
            var stockL = await _integrationAPI.GetStock(APIConstant.ALL);
            var branchLBE = await _branchService.GetBranch(APIConstant.ALL);
            var stockCatL = await _stockCatService.GetStockCat(APIConstant.ALL);
            var stockTypeL = await _stockTypeService.GetStockType(APIConstant.ALL);
            int TotalStockAvailable = 0;
            decimal TotalStockWeightAvailable = 0;

            if (stockL != null && stockL.ResponseCode == APIResponseCode.SUCCESS && stockL.stocks != null && stockL.stocks.Any())
            {
                TotalStockAvailable = stockL.stocks.Where(i => i.status == "1").Count();
                TotalStockWeightAvailable = stockL.stocks.Where(i => i.status == "1").Sum(x => x.weight);
            }

            return new StockList
            {
                Stocks = stockL?.stocks?.OrderByDescending(i => i.createdDate).ThenByDescending(x => x.modelCode).ToList(),
                Branches = branchLBE.branchsBE,
                StockCats = stockCatL.stockCats,
                StockTypes = stockTypeL.stockTypes,
                TotalStockAvailable = TotalStockAvailable,
                TotalStockWeightAvailable = TotalStockWeightAvailable
            };
        }

        public async Task<StockListV2> PrepareStockListV2()
        {
            //var stockL = await _integrationAPI.GetStock(APIConstant.ALL);
            //var branchLBE = await _branchService.GetBranch(APIConstant.ALL);
            //var stockCatL = await _stockCatService.GetStockCat(APIConstant.ALL);
            //var stockTypeL = await _stockTypeService.GetStockType(APIConstant.ALL);
            //var ret = new StockListV2();

            //if (stockL != null && stockL.ResponseCode == APIResponseCode.SUCCESS && stockL.stocks != null && stockL.stocks.Any())
            //{
            //    ret.stocks = stockL.stocks.Select(s => new StockDetailsInfo(s, branchLBE, stockCatL, stockTypeL))
            //        .OrderByDescending(i => i.createdDate).ThenByDescending(x => x.modelCode).ToList();
            //}

            //return ret;

            // Parallelize API calls
            var stockTask = _integrationAPI.GetStock(APIConstant.ALL);
            var branchTask = _branchService.GetBranch(APIConstant.ALL);
            var stockCatTask = _stockCatService.GetStockCat(APIConstant.ALL);
            var stockTypeTask = _stockTypeService.GetStockType(APIConstant.ALL);

            await Task.WhenAll(stockTask, branchTask, stockCatTask, stockTypeTask);

            var stockL = stockTask.Result;
            var branchLBE = branchTask.Result;
            var stockCatL = stockCatTask.Result;
            var stockTypeL = stockTypeTask.Result;

            var ret = new StockListV2();

            // Defensive null checks and partial result handling
            if (stockL == null)
                return ret;

            if (stockL.ResponseCode != APIResponseCode.SUCCESS || stockL.stocks == null || !stockL.stocks.Any())
                return ret;

            // Defensive checks for other dependencies
            //if (branchLBE == null || stockCatL == null || stockTypeL == null)
            //{
                // Optionally, set error codes or log issues
                // ret.ResponseCode = APIResponseCode.PARTIAL_FAILURE;
                // You may want to proceed with what you have, or return early
            //}

            // Map and order stocks
            ret.stocks = stockL.stocks
                .Select(s => new StockDetailsInfo(s, branchLBE, stockCatL, stockTypeL))
                .OrderByDescending(i => i.createdDate)
                .ThenByDescending(x => x.modelCode)
                .ToList();

            return ret;
        }

        public async Task<StockList> GetTotalStockInfoCount()
        {
            var stockL = await _integrationAPI.GetStock(APIConstant.ALL);
            int TotalStockAvailable = 0;
            decimal TotalStockWeightAvailable = 0;

            if (stockL != null && stockL.ResponseCode == APIResponseCode.SUCCESS && stockL.stocks != null && stockL.stocks.Any())
            {
                TotalStockAvailable = stockL.stocks.Where(i => i.status == "1").Count();
                TotalStockWeightAvailable = stockL.stocks.Where(i => i.status == "1").Sum(x => x.weight);
            }

            return new StockList
            {
                TotalStockAvailable = TotalStockAvailable,
                TotalStockWeightAvailable = TotalStockWeightAvailable
            };
        }


        // [TODO]: Addon Validation
        public async Task<EditStock> PrepareAddStock()
        {
            var branchs = await _branchService.GetBranch(APIConstant.ACTIVE);
            var stockCatL = await _stockCatService.GetStockCat(APIConstant.ACTIVE);
            var stockTypeL = await _stockTypeService.GetStockType(APIConstant.ACTIVE);

            return new EditStock
            {
                Stock = new Stock(),
                Branches = branchs.branchsBE,
                StockCats = stockCatL.stockCats,
                StockTypes = stockTypeL.stockTypes
            };
        }

        public async Task<Stock> AddStock(Stock stock)
        {
            #region Validation
            // Stock Code Validation
            var existingStockCode = await _integrationAPI.GetStockByCode(stock.modelCode);

            if (existingStockCode != null && existingStockCode.ResponseCode == APIResponseCode.SUCCESS)
            {
                return new Stock()
                {
                    ResponseCode = APIResponseCode.STOCK_CODE_EXIST,
                    ResponseMsg = APIResponseCode.STOCK_CODE_EXIST_MSG
                };
            }
            else if (existingStockCode.ResponseCode == APIResponseCode.FAILURE)
            {
                return new Stock()
                {
                    ResponseCode = existingStockCode.ResponseCode,
                    ResponseMsg = existingStockCode.ResponseMsg
                };
            }

            #endregion

            // Default preset
            stock.quantity = 1;
            Stock ret = await _integrationAPI.AddStock(stock);

            return ret;
        }

        // [TODO]: Addon Validation
        public async Task<EditStock> PrepareEditStock(string guid)
        {
            var response = await _integrationAPI.GetStockByGUID(guid);
            var branchs = await _branchService.GetBranch(APIConstant.ACTIVE);
            var stockCatL = await _stockCatService.GetStockCat(APIConstant.ACTIVE);
            var stockTypeL = await _stockTypeService.GetStockType(APIConstant.ACTIVE);

            return new EditStock
            {
                Stock = response,
                Branches = branchs.branchsBE,
                StockCats = stockCatL.stockCats,
                StockTypes = stockTypeL.stockTypes,
                ResponseCode = APIResponseCode.SUCCESS,
                ResponseMsg = APIResponseCode.SUCCESS.ToString()
            };
        }

        public async Task<Stock> UpdateStock(Stock stock)
        {
            #region Validation
            // Stock Code Validation
            var existingStockCode = await _integrationAPI.GetStockByCode(stock.modelCode);

            if (existingStockCode != null && existingStockCode.generatedUUID != stock.generatedUUID && existingStockCode.ResponseCode == APIResponseCode.SUCCESS)
            {
                return new Stock()
                {
                    ResponseCode = APIResponseCode.STOCK_CODE_EXIST,
                    ResponseMsg = APIResponseCode.STOCK_CODE_EXIST_MSG
                };
            }
            else if (existingStockCode.ResponseCode == APIResponseCode.FAILURE)
            {
                return new Stock()
                {
                    ResponseCode = existingStockCode.ResponseCode,
                    ResponseMsg = existingStockCode.ResponseMsg
                };
            }

            #endregion

            Stock ret = await _integrationAPI.UpdateStock(stock);

            return ret;
        }

        public async Task<List<SelectListItem>> GetStockNameDropdown(string branchUUID = "")
        {
            List<SelectListItem> selectListItems_StockList = new();

            var stockL = await GetStock(APIConstant.ACTIVE);
            if (stockL == null || stockL.ResponseCode != APIResponseCode.SUCCESS || stockL.stocks == null)
            {
                return selectListItems_StockList;
            }

            if (string.IsNullOrEmpty(branchUUID))
            {
                return stockL.stocks
                    .Select(stock => new SelectListItem
                    (
                        stock.modelCode + " - " + stock.stockName,
                        stock.generatedUUID + " - " + stock.concurrentStamp,
                        false
                    )).ToList();
            }

            return stockL.stocks
                .Where(stock => stock.branchUUID == branchUUID)
                .Select(stock => new SelectListItem
                (
                    stock.modelCode + " - " + stock.stockName,
                    stock.generatedUUID + " - " + stock.concurrentStamp,
                    false
                )).ToList();
        }

        public async Task<ViewStockVM> ViewStock(string guid)
        {
            ViewStockVM ret = new ViewStockVM();

            ret.StockInfo = await PrepareEditStock(guid);

            if (ret.StockInfo != null && ret.StockInfo.ResponseCode == APIResponseCode.SUCCESS)
            {
                // Proceeed to call Audit Trail Integration
                var apiAuditRet = await _integrationAPI.GetAuditTrailByModuleByAffectedUUID(_moduleType, ret.StockInfo.Stock.generatedUUID);

                if (apiAuditRet != null/* && apiAuditRet.ResponseCode == APIResponseCode.SUCCESS*/)
                {
                    var userList = _userRepository.GetAllUsers(true);
                    
                    ret.AuditTrailInfo = apiAuditRet;

                    // Remap CreatedBy UUID 
                    foreach (var item in ret.AuditTrailInfo.data)
                    {
                        if (userList?.Any(x => x.ID == item.createdBy) ?? false)
                        {
                            item.fullname = userList?.FirstOrDefault(x => x.ID == item.createdBy)?.FullName ?? string.Empty;
                        }
                        else
                        {
                            var staffList = await _staffService.GetStaffByGUID(item.createdBy);
                            item.fullname = staffList.staffName;
                        }
                    }

                    ret.ResponseCode = APIResponseCode.SUCCESS;
                    ret.ResponseMsg = APIResponseCode.SUCCESS;
                }
                else
                {
                    ret.ResponseCode = APIResponseCode.FAILURE;
                    ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
                }

            }
            else
            {
                ret.ResponseCode = APIResponseCode.FAILURE;
                ret.ResponseMsg = APIResponseCode.FAILURE_MSG;
            }

            return ret;
        }

        public async Task<Stock?> VerifyStockByCodeAndBranch(VerifyStockDTO dto)
        {
            var existingStockCode = await _integrationAPI.GetStockByCode(dto.StockCode);

            if (existingStockCode != null)
            {
                if (dto.User_Roles.Contains(RoleConstant.Developer) || dto.User_Roles.Contains(RoleConstant.Admin))
                {
                    return existingStockCode;
                }
                else
                {
                    if (existingStockCode.branchUUID == dto.User_BranchUUID)
                    {
                        return existingStockCode;
                    }
                }
            }
           
            return null;
        }
    }
}
