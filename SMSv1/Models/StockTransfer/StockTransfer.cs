using SMSv1.Enums;
using SMSv1.Helper;
using System.ComponentModel.DataAnnotations;

namespace SMSv1.Models
{
    public class StockTransfer : APIResponse
    {
        public int recordNo { get; set; }

        public string requestType { get; set; }

        public string staffUUID { get; set; }

        [Required(ErrorMessage = "Staff Code Field is required.")]
        public string staffCode { get; set; }

        public string staffName { get; set; }
        public DateTime transferDate { get; set; }

        public DateTime createdDate { get; set; }

        public DateTime? expiredDate { get; set; }

        public string createdBy { get; set; }

        public int status { get; set; }

        public string generatedUUID { get; set; } = string.Empty;

        public DateTime? modifiedDate { get; set; }

        public string modifiedBy { get; set; }

        public string? concurrentStamp { get; set; } = string.Empty; // Need to inform Backend to include
        
        public string remarks { get; set; } = string.Empty;

        public string statusDisplay => CommonHelper.GetDescription((StockTransferStatusEnum)status);

        public string transferDateDisplay => CommonHelper.ConvertToFrontendDateTime(transferDate);
        public List<TransferStockList> stockList { get; set; }
    }

    public class TransferStockList
    {
        public int recordNo { get; set; }
        public string itemGeneratedUUID { get; set; }
        public string branchFromUUID { get; set; }
        public string branchFromName { get; set; }
        public string branchFromCode { get; set; }
        public string branchToUUID { get; set; }
        public string branchToName { get; set; }
        public string branchToCode { get; set; }
        public DateTime createdDate { get; set; }
        public string createdBy { get; set; }
        public string modifiedBy { get; set; }
        public DateTime? modifiedDate { get; set; }
        public int status { get; set; }
        public string generatedUUID { get; set; } = string.Empty;
        public string stockNameDisplay { get; set; }
    }

    public class GetStockTransferResponse : APIResponse
    {
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public List<StockTransfer> stockTransfers { get; set; }
        public StockTransfer stockTransfer { get; set; }

    }

    public class AddStockTransferRequest
    {
        public string staffUUID { get; set; }
        public string transferTo { get; set; }  //BranchToUUID
        public List<Stock> stockList { get; set; } = new List<Stock>();
        public DateTime? transferDate { get; set; }

        //public string branchFromUUID { get; set; }
        //public DateTime createdDate { get; set; }
        public string userUUID { get; set; }

        public class Stock
        {
            public string branchUUID { get; set; } //BranchFromUUID
            public string generatedUUID { get; set; }  //StockUUID
            public string concurrentStamp { get; set; }
        }
    }

    public class UpdateStockTransferModel : APIResponse
    {
        public string staffUUID { get; set; }
        public string generatedUUID { get; set; }
        public string requestType { get; set; }
        public string userUUID { get; set; }
    }
}
