using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class MemberLBE : APIResponse
    {
        public List<MemberBE> membersBE { get; set; }
    }
}
