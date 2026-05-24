using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IStockTypeService
    {
        Task<StockTypeL> GetStockType(int statusID);
        Task<StockType> GetStockTypeByGUID(string generatedUUID);
        Task<StockType> UpdateStockType(StockType stockType);
        Task<StockType> AddStockType(StockType stockType);
    }
}
