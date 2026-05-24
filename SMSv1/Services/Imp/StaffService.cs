using Microsoft.AspNetCore.Mvc.Rendering;
using SMSv1.Constant;
using SMSv1.Enums;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class StaffService: IStaffService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public StaffService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<StaffL> GetStaff(int statusID)
        {
            StaffL ret = await _integrationAPI.GetStaff(statusID);

            return ret;
        }

        public async Task<Staff> GetStaffByCode(string code)
        {
            Staff ret = await _integrationAPI.GetStaffByCode(code);

            return ret;
        }

        public async Task<Staff> GetStaffByGUID(string generatedUUID)
        {
            Staff ret = await _integrationAPI.GetStaffByGUID(generatedUUID);

            return ret;
        }
        public async Task<Staff> UpdateStaff(Staff Staff)
        {
            Staff ret = await _integrationAPI.UpdateStaff(Staff);

            return ret;
        }
        public async Task<Staff> AddStaff(Staff Staff)
        {
            Staff.status = (int)StaffStatusEnum.Active;

            Staff ret = await _integrationAPI.AddStaff(Staff);

            return ret;
        }

        public async Task<List<SelectListItem>> GetStaffNameDropdown()
        {
            List<SelectListItem> selectListItems_StaffList = new();

            var staffL = await GetStaff(APIConstant.ALL);
            if (staffL.ResponseCode != APIResponseCode.SUCCESS)
            {
                return selectListItems_StaffList;
            }

            return staffL.staffs
                .Select(staff => new SelectListItem
                (
                    staff.staffCode,
                    staff.generatedUUID,
                    false
                )).ToList();
        }
    }
}
