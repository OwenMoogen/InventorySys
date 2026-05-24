using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IStockCatService
    {
        Task<StockCatL> GetStockCat(int statusID);
        Task<StockCat> GetStockCatByGUID(string generatedUUID);
        Task<StockCat> UpdateStockCat(StockCat stockCat);
        Task<StockCat> AddStockCat(StockCat stockCat);
    }
}
