using SMSv1.Constant;
using SMSv1.Helper;
using SMSv1.Integration;
using SMSv1.Models;
using SMSv1.ViewModels;

namespace SMSv1.Services.Imp
{
    public class MemberService: IMemberService
    {
        private readonly IIntegrationAPI _integrationAPI;

        public MemberService(IIntegrationAPI integrationAPI)
        {
            _integrationAPI = integrationAPI;
        }

        public async Task<MemberL> GetMember(int statusID)
        {
            MemberL ret = new MemberL();

            var apiResult = await _integrationAPI.GetMember(statusID);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = MemberModelMapping.ToMemberLModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<Member> AddMember(Member member)
        {
            Member ret = new Member();

            var memberBE = MemberModelMapping.ToMemberBEModelMapping(member);

            var apiResult = await _integrationAPI.AddMember(memberBE);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = MemberModelMapping.ToMemberModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<Member> GetMemberByGUID(string generatedUUID)
        {
            Member ret = new Member();

            var apiResult = await _integrationAPI.GetMemberByGUID(generatedUUID);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = MemberModelMapping.ToMemberModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<Member> UpdateMember(Member member)
        {
            Member ret = new Member();

            var memberBE = MemberModelMapping.ToMemberBEModelMapping(member);

            var apiResult = await _integrationAPI.UpdateMember(memberBE);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = MemberModelMapping.ToMemberModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<Member> RenewMember(Member member)
        {
            Member ret = new Member();

            var memberBE = MemberModelMapping.ToMemberBEModelMapping(member);

            var apiResult = await _integrationAPI.RenewMember(memberBE);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = MemberModelMapping.ToMemberModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }

        public async Task<Member> GetMemberByCode(string code)
        {
            Member ret = new Member();

            var apiResult = await _integrationAPI.GetMemberByCode(code);

            // Then Service will do Model Mapping
            if (apiResult != null && apiResult.ResponseCode == APIResponseCode.SUCCESS)
            {
                ret = MemberModelMapping.ToMemberModelMapping(apiResult);
            }
            else
            {
                ret.ResponseCode = apiResult.ResponseCode;
                ret.ResponseMsg = apiResult.ResponseMsg;
            }

            return ret;
        }
    }
}
