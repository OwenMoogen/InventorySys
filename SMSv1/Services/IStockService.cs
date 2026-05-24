using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Areas.Identity.Data;
using SMSv1.DTO;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IStockService
    {
        Task<StockL> GetStock(int statusID);
        Task<StockList> PrepareStockList();
        Task<StockListV2> PrepareStockListV2();
        Task<StockList> GetTotalStockInfoCount();
        Task<EditStock> PrepareAddStock();
        Task<Stock> AddStock(Stock stock);
        Task<EditStock> PrepareEditStock(string guid);
        Task<Stock> UpdateStock(Stock stock);
        Task<List<SelectListItem>> GetStockNameDropdown(string branchUUID = "");
        Task<ViewStockVM> ViewStock(string guid);
        Task<Stock?> VerifyStockByCodeAndBranch(VerifyStockDTO dto);

    }
}
