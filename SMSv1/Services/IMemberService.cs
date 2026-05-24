using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services
{
    public interface IMemberService
    {
        Task<MemberL> GetMember(int statusID);
        Task<Member> AddMember(Member member);
        Task<Member> GetMemberByGUID(string generatedUUID);
        Task<Member> UpdateMember(Member member);
        Task<Member> RenewMember(Member member);
        Task<Member> GetMemberByCode(string code);
    }
}
