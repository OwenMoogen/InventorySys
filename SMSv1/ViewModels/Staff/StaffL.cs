using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class StaffL: APIResponse
    {
        public List<Staff> staffs { get; set; } = new List<Staff>();
    }
}
