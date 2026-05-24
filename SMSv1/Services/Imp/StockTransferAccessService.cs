using SMSv1.Enums;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class StockTransferAccessService: IStockTransferAccessService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public StockTransferAccessService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<StockTransferAccessL> GetStockTransferAccessStaffListing()
        {
            StockTransferAccessL ret = await _integrationAPI.GetStockTransferAccessStaffListing();

            if (ret?.stockTransferAccessList?.Any() == true)
            {
                foreach (var item in ret.stockTransferAccessList)
                {
                    if (item.status == (int)StockTransferAccessStatusEnum.Active
                            && item.expiredDate.HasValue
                            && DateTime.Now.Date > item.expiredDate.Value.Date
                       )
                    {
                        item.status = (int)StockTransferAccessStatusEnum.Expired;
                    }
                }
            }
            
            return ret;
        }

        public async Task<StockTransferAccess> AddStaffStockTransferAccess(StockTransferAccessAddModel staff)
        {
            staff.status = (int)StaffStatusEnum.Active;

            staff.startDate = Helper.CommonHelper.ConvertToBackendDateTime(staff.startDateDisplay);
            staff.expiredDate = Helper.CommonHelper.ConvertToBackendDateTime(staff.expiredDateDisplay);
            StockTransferAccess ret = await _integrationAPI.AddStaffStockTransferAccess(staff);

            return ret;
        }

        public async Task<bool> ValidateStaffStockTransferAccess(StockTransferAccess staff)
        {
            bool ret = await _integrationAPI.ValidateStaffStockTransferAccess(staff);

            return ret;
        }
    }
}
