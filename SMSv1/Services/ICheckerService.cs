using SMSv1.Areas.Identity.Data;
using SMSv1.Models;
using SMSv1.Models.Checker;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface ICheckerService
    {
        Task<GetAllCheckerVM> GetAllChecker(string branchUUID);
        Task<Staff> VerifyStaffByStaffCode(string staffCode);
        Task<AddChecker> AddChecker(string staffList, ApplicationUser user);
        Task<ResumeChecker> GetChecker(string batchNo);
        Task<ResumeChecker> GetChecker(UpdateStockScanned inputDto);
        Task<UpdateStockScanned> UpdateChecker(string batchNo, string stockScannedString);
        Task<UpdateStockScanned> SubmitChecker(string batchNo, ApplicationUser user);
        Task<ViewChecker> ViewChecker(string batchNo);

    }
}
