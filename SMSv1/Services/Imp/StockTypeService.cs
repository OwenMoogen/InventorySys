using SMSv1.Constant;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class StockTypeService: IStockTypeService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public StockTypeService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<StockTypeL> GetStockType(int statusID)
        {
            StockTypeL ret = await _integrationAPI.GetStockType(statusID);

            return ret;
        }

        public async Task<StockType> GetStockTypeByGUID(string generatedUUID)
        {
            StockType ret = await _integrationAPI.GetStockTypeByGUID(generatedUUID);

            return ret;
        }
        public async Task<StockType> UpdateStockType(StockType stockType)
        {
            // Validation on Stock Catergory Name
            var validateNewStockType = await ValidateStockCatName(stockType);

            if (validateNewStockType.ResponseCode != APIResponseCode.SUCCESS)
            {
                return validateNewStockType;
            }

            StockType ret = await _integrationAPI.UpdateStockType(stockType);

            return ret;
        }
        public async Task<StockType> AddStockType(StockType stockType)
        {
            // Validation on Stock Catergory Name
            var validateNewStockType = await ValidateStockCatName(stockType);

            if (validateNewStockType.ResponseCode != APIResponseCode.SUCCESS)
            {
                return validateNewStockType;
            }

            StockType ret = await _integrationAPI.AddStockType(stockType);

            return ret;
        }

        public async Task<StockType> ValidateStockCatName(StockType stockType)
        {
            // Validation on Stock Catergory Name
            var stockCatList = await GetStockType(APIConstant.ALL);

            if (stockCatList.stockTypes.Any(i => i.stockTypeName.Trim() == stockType.stockTypeName.Trim()))
            {
                return new StockType()
                {
                    ResponseCode = APIResponseCode.STOCK_TYPE_NAME_EXISTS,
                    ResponseMsg = APIResponseCode.STOCK_TYPE_NAME_EXISTS_MSG
                };
            }
            else
            {
                return new StockType()
                {
                    ResponseCode = APIResponseCode.SUCCESS,
                    ResponseMsg = APIResponseCode.SUCCESS
                };
            }
        }
    }
}
