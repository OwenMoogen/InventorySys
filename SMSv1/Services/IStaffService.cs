using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IStaffService
    {
        Task<StaffL> GetStaff(int statusID);
        Task<Staff> GetStaffByCode(string code);
        Task<Staff> GetStaffByGUID(string generatedUUID);
        Task<Staff> UpdateStaff(Staff staff);
        Task<Staff> AddStaff(Staff staff);
        Task<List<SelectListItem>> GetStaffNameDropdown();
    }
}
