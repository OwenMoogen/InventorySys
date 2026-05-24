using SMSv1.Constant;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class StockCatService: IStockCatService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public StockCatService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<StockCatL> GetStockCat(int statusID)
        {
            StockCatL ret = await _integrationAPI.GetStockCat(statusID);

            return ret;
        }

        public async Task<StockCat> GetStockCatByGUID(string generatedUUID)
        {
            StockCat ret = await _integrationAPI.GetStockCatByGUID(generatedUUID);

            return ret;
        }
        public async Task<StockCat> UpdateStockCat(StockCat stockCat)
        {
            // Validation on Stock Catergory Name
            var validateNewStockCat = await ValidateStockCatName(stockCat);

            if (validateNewStockCat.ResponseCode != APIResponseCode.SUCCESS)
            {
                return validateNewStockCat;
            }

            StockCat ret = await _integrationAPI.UpdateStockCat(stockCat);

            return ret;
        }
        public async Task<StockCat> AddStockCat(StockCat stockCat)
        {
            // Validation on Stock Catergory Name
            var validateNewStockCat = await ValidateStockCatName(stockCat);

            if(validateNewStockCat.ResponseCode != APIResponseCode.SUCCESS)
            {
                return validateNewStockCat;
            }

            StockCat ret = await _integrationAPI.AddStockCat(stockCat);

            return ret;
        }

        public async Task<StockCat> ValidateStockCatName(StockCat stockCat)
        {
            // Validation on Stock Catergory Name
            var stockCatList = await GetStockCat(APIConstant.ALL);

            if (stockCatList.stockCats.Any(i => i.categoryName.Trim() == stockCat.categoryName.Trim()))
            {
                return new StockCat()
                {
                    ResponseCode = APIResponseCode.STOCK_CAT_NAME_EXISTS,
                    ResponseMsg = APIResponseCode.STOCK_CAT_NAME_EXISTS_MSG
                };
            }
            else
            {
                return new StockCat()
                {
                    ResponseCode = APIResponseCode.SUCCESS,
                    ResponseMsg = APIResponseCode.SUCCESS
                };
            }
        }
    }
}
