using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class StockTransferL: APIResponse
    {
        public List<StockTransfer> stockTransferList { get; set; } = new List<StockTransfer>();

        public List<SelectListItem>? branchList { get; set; }
        public List<SelectListItem>? stockList { get; set; }
        public List<SelectListItem>? staffList { get; set; }
    }

    public class StockTransferAddVM
    {
        public List<SelectListItem>? branchList { get; set; }
        public List<SelectListItem>? stockList { get; set; }
        public List<SelectListItem>? staffList { get; set; }

        public List<string> selectedStockUUIDs { get; set; } //FORMAT = "stockUUID + concurrentStamp"
        public string selectedStaffCode { get; set; }
        public string selectedCurrentBranch { get; set; }
        public string selectedNewBranch { get; set; }

        public string transferDate { get; set; }
    }
}
