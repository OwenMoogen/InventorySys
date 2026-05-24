using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IBranchService
    {
        Task<BranchLBE> GetBranch(int statusID);
        Task<BranchBE> AddBranch(BranchBE branch);
        Task<BranchBE> GetBranchByGUID(string branchGUID);
        Task<BranchBE> UpdateBranch(BranchBE branch);
        Task<List<SelectListItem>> GetBranchNameDropdown();
    }
}
