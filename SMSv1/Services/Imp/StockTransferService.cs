using Microsoft.AspNetCore.Http;
using SMSv1.Constant;
using SMSv1.Enums;
using SMSv1.Helper;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.Repositories;
using SMSv1.ViewModels;
using System.Configuration;

namespace SMSv1.Services.Imp
{
    public class StockTransferService : IStockTransferService
    {
        private readonly IIntegrationAPI _integrationAPI;
        private readonly UserRepository _userRepository;

        public StockTransferService(IIntegrationAPI integrationAPI, IConfiguration configuration)
        {
            _integrationAPI = integrationAPI;
            _userRepository = new UserRepository(configuration);
        }

        public async Task<StockTransferList> GetAllStockTransfer(DateTime dateFrom, DateTime dateTo)
        {
            var userList = _userRepository.GetAllUsers(true);

            var apiResult = await _integrationAPI.GetAllStockTransferV2(dateFrom, dateTo);

            if (apiResult != null)
            {
                foreach (var item in apiResult.stockTransfers) {
                    var user = userList.FirstOrDefault(u => u.ID == item.createdBy);
                    if (user != null)
                    {
                        item.createdBy = user.FullName;
                    }
                    else
                    {
                        item.createdBy = string.Empty;
                    }
                }
         
                return apiResult;
            }
            else
                return new StockTransferList()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
        }

        //public async Task<GetStockTransferResponse> GetAllStockTransfer(DateTime dateFrom, DateTime dateTo)
        //{
        //    var userList = _userRepository.GetAllUsers(false);

        //    var apiResult = await _integrationAPI.GetAllStockTransfer(dateFrom, dateTo);

        //    if (apiResult != null)
        //    {
        //        foreach (var item in apiResult.stockTransfers)
        //        {
        //            var user = userList.FirstOrDefault(u => u.ID == item.staffUUID);
        //            if (user != null)
        //            {
        //                item.create = user.staffCode;
        //                item.staffName = user.name;
        //            }
        //        }

        //        return apiResult;
        //    }
        //    else
        //        return new GetStockTransferResponse()
        //        {
        //            ResponseCode = APIResponseCode.FAILURE,
        //            ResponseMsg = APIResponseCode.FAILURE_MSG
        //        };
        //}

        public async Task<GetStockTransferResponse> GetStockTransferByGUID(string generatedUUID)
        {
            var apiResult = await _integrationAPI.GetStockTransferByGUID(generatedUUID);

            if (apiResult != null)
            {
                apiResult.stockTransfer = await GetStocksWithDisplayNames(apiResult);
                return apiResult;
            }
            else
                return new GetStockTransferResponse()
                {
                    ResponseCode = APIResponseCode.FAILURE,
                    ResponseMsg = APIResponseCode.FAILURE_MSG
                };
        }

        public async Task<UpdateStockTransferModel> ConfirmStockTransfer(string generatedUUID, string staffUUID, string userUUID)
        {
            var request = new UpdateStockTransferModel()
            {
                generatedUUID = generatedUUID,
                staffUUID = staffUUID,
                requestType = "Bulk",
                userUUID = userUUID
            };

            return await _integrationAPI.ConfirmStockTransfer(request);
        }

        public async Task<UpdateStockTransferModel> CancelStockTransfer(string generatedUUID, string staffUUID, string userUUID)
        {
            var request = new UpdateStockTransferModel()
            {
                generatedUUID = generatedUUID,
                staffUUID = staffUUID,
                requestType = "Bulk" ,
                userUUID = userUUID
            };

            return await _integrationAPI.CancelStockTransfer(request);
        }


        //private List<StockTransfer> MapToStockTransfers(GetStockTransferResponse stockTransferLBE)
        //{
        //    if (stockTransferLBE?.stockTransfers == null)
        //        return new List<StockTransfer>();

        //    return stockTransferLBE.stockTransfers.SelectMany(st => st.StockList.Select(stockItem => new StockTransfer
        //    {
        //        staffCode = st.StaffUUID,
        //        branchFromUUID = stockItem.BranchFromUUID,
        //        branchToUUID = stockItem.BranchToUUID,
        //        transferDate = st.TransferDate,
        //        status = st.Status,
        //        generatedUUID = stockItem.GeneratedUUID ?? st.GeneratedUUID,
        //        updatedBy = stockItem.ModifiedBy,
        //        isSkipOTP = false // Defaulted, adjust if logic is available
        //    })).ToList();
        //}

        public async Task<StockTransfer> AddStockTransfer(StockTransferAddVM model, string createdBy)
        {
            var request = new AddStockTransferRequest
            {
                userUUID = createdBy,
                staffUUID = model.selectedStaffCode,
                transferTo = model.selectedNewBranch,
                transferDate = CommonHelper.ConvertToBackendDateTime(model.transferDate),
                stockList = model.selectedStockUUIDs.Select(item =>
                {
                    var parts = item.Split(" - ");
                    return new AddStockTransferRequest.Stock
                    {
                        branchUUID = model.selectedCurrentBranch,
                        generatedUUID = parts[0],
                        concurrentStamp = parts.Length > 1 ? parts[1] : ""
                    };
                }).ToList()
            };

            return await _integrationAPI.AddStockTransfer(request);
        }

        public async Task<StockTransfer> GetStocksWithDisplayNames(GetStockTransferResponse apiResult)
        {
            if (apiResult?.stockTransfer?.stockList?.Any() == true)
            {
                var stockResponse = await _integrationAPI.GetStock((short)StockStatusEnum.All);

                var stockDictionary = stockResponse?.stocks?
                    .Where(x => !string.IsNullOrEmpty(x.generatedUUID))
                    .ToDictionary(x => x.generatedUUID, x => x)
                    ?? new Dictionary<string, Stock>();

                PopulateStockDisplayNames(apiResult.stockTransfer.stockList, stockDictionary);
            }

            return apiResult.stockTransfer;
        }

        private void PopulateStockDisplayNames(List<TransferStockList> stockItems, Dictionary<string, Stock> stockDictionary)
        {
            foreach (var stockItem in stockItems)
            {
                if (!string.IsNullOrEmpty(stockItem.itemGeneratedUUID) &&
                    stockDictionary.TryGetValue(stockItem.itemGeneratedUUID, out var stock))
                {
                    stockItem.stockNameDisplay = FormatStockDisplayName(stock);
                }
            }
        }

        private string FormatStockDisplayName(Stock stock)
        {
            if (stock == null)
                return string.Empty;

            if (string.IsNullOrEmpty(stock.modelCode) && string.IsNullOrEmpty(stock.stockName))
                return string.Empty;

            if (string.IsNullOrEmpty(stock.modelCode))
            {
                return $" - {stock.stockName}";
            }

            if (string.IsNullOrEmpty(stock.stockName))
            {
                return $"{stock.modelCode} - ";
            }

            return $"{stock.modelCode} - {stock.stockName}";
        }

    }
}
