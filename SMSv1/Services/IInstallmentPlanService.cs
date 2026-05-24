using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IInstallmentPlanService
    {
        Task<InstallmentPlanResponse> GetInstallmentPlan(int statusID);
        Task<InstallmentPlan> AddInstallmentPlan(InstallmentPlan InstallmentPlan);
        Task<InstallmentPlan> GetInstallmentPlanByGUID(string InstallmentPlanGUID);
        Task<InstallmentPlan> UpdateInstallmentPlan(InstallmentPlan InstallmentPlan);
    }
}
