using SMSv1.Models;
using System.Globalization;
using SMSv1.ViewModels;

namespace SMSv1.Helper
{
    public static class MemberModelMapping
    {
        public static Member ToMemberModelMapping(MemberBE memberBE)
        {
            if (memberBE != null)
            {
                return new Member()
                {
                    RecordNo = memberBE.record_no,
                    MemberCode = memberBE.memberCode,
                    Name = memberBE.name,
                    NRIC = memberBE.nric,
                    PhoneNumber = memberBE.phoneNumber,
                    StartDate = memberBE.startDate?.ToString("dd-MM-yyyy"),
                    ExpiryDate = memberBE.expiryDate?.ToString("dd-MM-yyyy"),
                    ValidityPeriod = memberBE.validityPeriod,
                    Status = memberBE.status,
                    CreatedBy = memberBE.createdBy,
                    CreatedDate = memberBE.createdDate,
                    ModifiedBy = memberBE.modifiedBy,
                    ModifiedDate = memberBE.modifiedDate,
                    ConcurrentStamp = memberBE.concurrentStamp,
                    ResponseCode = memberBE.ResponseCode,
                    ResponseMsg = memberBE.ResponseMsg,
                    GeneratedUUID = memberBE.generatedUUID,
                    PointBalance = memberBE.pointBalance
                };
            }

            return new Member();
        }

        public static List<Member> ToMemberListModelMapping(List<MemberBE> memberListBE)
        {
            if (memberListBE != null)
            {
                List<Member>? memberList = memberListBE?.Select(x =>
                new Member()
                {
                    RecordNo = x.record_no,
                    MemberCode = x.memberCode,
                    Name = x.name,
                    NRIC = x.nric,
                    PhoneNumber = x.phoneNumber,
                    StartDate = x.startDate?.ToString("dd-MM-yyyy"),
                    ExpiryDate = x.expiryDate?.ToString("dd-MM-yyyy"),
                    ValidityPeriod = x.validityPeriod,
                    Status = x.status,
                    CreatedBy = x.createdBy,
                    CreatedDate = x.createdDate,
                    ModifiedBy = x.modifiedBy,
                    ModifiedDate = x  .modifiedDate,
                    ConcurrentStamp = x.concurrentStamp,
                    ResponseCode = x.ResponseCode,
                    ResponseMsg = x.ResponseMsg,
                    GeneratedUUID = x.generatedUUID,
                    PointBalance = x.pointBalance
                }).ToList();

                return memberList;
            }

            return new List<Member>();
        }

        public static MemberBE ToMemberBEModelMapping(Member member)
        {
            if (member != null)
            {
                return new MemberBE()
                {
                    record_no = member.RecordNo,
                    memberCode = member.MemberCode,
                    name = member.Name,
                    nric = member.NRIC,
                    phoneNumber = member.PhoneNumber,
                    startDate = DateTime.TryParseExact(member.StartDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startdateTime) ? startdateTime : null,
                    expiryDate = DateTime.TryParseExact(member.ExpiryDate, new string[] { "dd-MM-yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime enddateTime) ? enddateTime : null,
                    validityPeriod = member.ValidityPeriod,
                    status = member.Status,
                    createdBy = member.CreatedBy,
                    createdDate = member.CreatedDate,
                    modifiedBy = member.ModifiedBy,
                    modifiedDate = member.ModifiedDate,
                    concurrentStamp = member.ConcurrentStamp,
                    ResponseCode = member.ResponseCode,
                    ResponseMsg = member.ResponseMsg,
                    generatedUUID = member.GeneratedUUID,
                    pointBalance = member.PointBalance
                };
            }

            return new MemberBE();
        }

        public static MemberL ToMemberLModelMapping(MemberLBE inputObj)
        {
            if (inputObj != null)
            {
                return new MemberL()
                {
                    ResponseCode = inputObj.ResponseCode,
                    ResponseMsg = inputObj.ResponseMsg,
                    members = ToMemberListModelMapping(inputObj.membersBE)
                };
            }

            return new MemberL();
        }
    }
}
