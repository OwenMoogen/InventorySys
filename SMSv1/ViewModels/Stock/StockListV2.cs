using SMSv1.Enums;
using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class StockListV2
    {
        public int TotalStockAvailable { get; set; }
        public decimal TotalStockWeightAvailable { get; set; }
        public List<StockDetailsInfo> stocks { get; set; } = new List<StockDetailsInfo>();
    }

    public class StockDetailsInfo : Stock
    {
        // Display
        public string CategoryName { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;

        // Default constructor
        public StockDetailsInfo() { }

        // Constructor that takes a Stock object and copies its values
        public StockDetailsInfo(Stock s)
        {
            this.modelCode = s.modelCode;
            this.stockName = s.stockName;
            this.description = s.description;
            this.stockCategoryUUID = s.stockCategoryUUID;
            this.stockTypeUUID = s.stockTypeUUID;
            this.branchUUID = s.branchUUID;
            this.weight = s.weight;
            this.unit = s.unit;
            this.quantity = s.quantity;
            this.status = s.status;
            this.createdBy = s.createdBy;
            this.createdDate = s.createdDate;
            this.modifiedBy = s.modifiedBy;
            this.modifiedDate = s.modifiedDate;
            this.concurrentStamp = s.concurrentStamp;
            this.generatedUUID = s.generatedUUID;
        }

        public StockDetailsInfo(Stock s, BranchLBE branchLBE, StockCatL stockCatL, StockTypeL stockTypeL)
        {
            this.modelCode = s.modelCode;
            this.stockName = s.stockName;
            this.description = s.description;
            this.stockCategoryUUID = s.stockCategoryUUID;
            this.stockTypeUUID = s.stockTypeUUID;
            this.branchUUID = s.branchUUID;
            this.weight = s.weight;
            this.unit = s.unit;
            this.quantity = s.quantity;
            this.status = s.status;
            this.createdBy = s.createdBy;
            this.createdDate = s.createdDate;
            this.modifiedBy = s.modifiedBy;
            this.modifiedDate = s.modifiedDate;
            this.concurrentStamp = s.concurrentStamp;
            this.generatedUUID = s.generatedUUID;
            this.BranchName = branchLBE?.branchsBE?.Where(x => x.generatedUUID == s.branchUUID).Select(x => x.branchName).FirstOrDefault() ?? string.Empty;
            this.CategoryName = stockCatL?.stockCats?.Where(x => x.generatedUUID == s.stockCategoryUUID).Select(x => x.categoryCode).FirstOrDefault() ?? string.Empty;
            this.StatusName = Enum.TryParse(s.status, out StockStatusEnum Status) ? Status.ToString() : string.Empty;
        }
    }
}
