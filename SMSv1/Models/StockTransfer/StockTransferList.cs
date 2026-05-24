using SMSv1.Enums;
using SMSv1.Helper;

namespace SMSv1.Models
{
    public class StockTransferList : APIResponse
    {
        public DateTime dateFrom { get; set; }
        public DateTime dateTo { get; set; }
        public List<StockTransferItemList> stockTransfers { get; set; }
    }

    public class StockTransferItemList
    {
        public int recordNo { get; set; }
        public string requestType { get; set; }
        public string staffUUID { get; set; }
        public string staffCode { get; set; }
        public string staffName { get; set; }
        public string branchFromUUID { get; set; }
        public string branchFromName { get; set; }
        public string branchFromCode { get; set; }
        public string branchToUUID { get; set; }
        public string branchToName { get; set; }
        public string branchToCode { get; set; }
        public DateTime transferDate { get; set; }
        public string transferDateDisplay => CommonHelper.ConvertToFrontendDateTime(transferDate);
        public DateTime createdDate { get; set; }
        public DateTime? expiredDate { get; set; }
        public string createdBy { get; set; }
        public int status { get; set; }
        public string statusDisplay => CommonHelper.GetDescription((StockTransferStatusEnum)status);
        public string generatedUUID { get; set; } = string.Empty;
        public string remarks { get; set; } = string.Empty;
    }
}
