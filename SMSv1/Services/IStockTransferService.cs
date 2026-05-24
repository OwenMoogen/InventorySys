using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IStockTransferService
    {
        Task<StockTransferList> GetAllStockTransfer(DateTime dateFrom, DateTime dateTo);
        Task<GetStockTransferResponse> GetStockTransferByGUID(string generatedUUID);
        Task<UpdateStockTransferModel> CancelStockTransfer(string generatedUUID, string staffUUID, string userUUID);
        Task<UpdateStockTransferModel> ConfirmStockTransfer(string generatedUUID, string staffUUID, string userUUID);
        Task<StockTransfer> AddStockTransfer(StockTransferAddVM model, string createdBy);
        Task<StockTransfer> GetStocksWithDisplayNames(GetStockTransferResponse apiResult);
    }
}
