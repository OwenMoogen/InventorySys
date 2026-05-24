using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface ISystemLookupService
    {
        Task<SystemLookupL> GetAllSystemLookup();
        Task<SystemLookUp> AddBranch(SystemLookUp inputDto);
        Task<SystemLookUp> UpdateBranch(SystemLookUp SystemLookUp);
    }
}
