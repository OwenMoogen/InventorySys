using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IStockTransferAccessService
    {
        Task<StockTransferAccessL> GetStockTransferAccessStaffListing();
        Task<StockTransferAccess> AddStaffStockTransferAccess(StockTransferAccessAddModel staff);
        Task<bool> ValidateStaffStockTransferAccess(StockTransferAccess staff);
    }
}
