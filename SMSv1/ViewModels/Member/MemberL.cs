using SMSv1.Models;

namespace SMSv1.ViewModels
{
    public class MemberL: APIResponse
    {
        public List<Member> members { get; set; }
    }
}
